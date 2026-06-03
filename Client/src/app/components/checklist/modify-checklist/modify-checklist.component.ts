import { Component, inject, input, output, signal } from '@angular/core';
import { ChecklistService } from '../../../services/checklist.service';
import { FormsModule } from '@angular/forms';
import type { Checklist, ChecklistItem } from '../../../models/checklist.models';
import { CreateChecklistItemRequest, CreateChecklistRequest } from '../../../dtos/checklist.dtos';
import { Router } from '@angular/router';
import { LucidePlus, LucideX } from '@lucide/angular';
import { ToastService } from '../../../services/toast.service';

@Component({
  selector: 'app-modify-checklist',
  imports: [FormsModule, LucidePlus, LucideX],
  templateUrl: './modify-checklist.component.html',
  styleUrl: './modify-checklist.component.scss',
})
export class ModifyChecklistComponent {
  errorMessage = signal<string | null>(null);
  service = inject(ChecklistService);
  router = inject(Router);
  toastService = inject(ToastService);

  embedded = input<boolean>(false);
  close = output<void>();
  saved = output<void>();

  currentChecklist = this.service.currentChecklist;
  showAddItemInput = signal(false);
  newItemName: string = '';
  newChecklistName: string = '';

  newChecklistItems = signal<CreateChecklistItemRequest[]>([]);

  removeNewItem(index: number) {
    this.newChecklistItems.update(items => items.filter((_, i) => i !== index));
  }

  updateNewItemName(index: number, name: string) {
    this.newChecklistItems.update(items =>
      items.map((item, i) => i === index ? { ...item, name } : item)
    );
  }

  deleteItem(item: ChecklistItem, checklist: Checklist) {
    if (!item || !checklist) {
      return;
    }

    const updatedItems = this.currentChecklist()?.items.filter((i) => i.id !== item.id);

    this.currentChecklist.set({
      ...checklist,
      items: updatedItems ?? [],
    });
  }

  async addItem() {
    const name = this.newItemName;

    if (!name.trim()) return;

    const newItem: CreateChecklistItemRequest = {
      name,
    };

    this.newChecklistItems.update(items => [...items, newItem]);

    this.newItemName = '';
    this.showAddItemInput.set(false);
  }

  updateChecklistName(name: string) {
    this.currentChecklist.update(c => {
      if (!c) {
        return c;
      }
      return {
        ...c,
        name,
      };
    });
  }

  updateItemName(itemId: number, name: string) {
    this.currentChecklist.update(c => {
      if (!c) {
        return c;
      }

      return {
        ...c,
        items: c.items.map(item =>
          item.id === itemId ? { ...item, name } : item
        ),
      };
    });
  }
  async onUpdateChecklist(checklist: Checklist) {
    try {
      await this.service.editChecklist(checklist, this.newChecklistItems());
      this.toastService.success(`Mallen "${checklist.name}" har uppdaterats.`);
      this.newChecklistItems.set([]);
      await this.continueAfterSave();
    } catch (error) {
      console.error('Kunde inte uppdatera checklistan', error);
      this.toastService.error('Kunde inte uppdatera mallen.');
    }
  }

  async onCreateChecklist() {
    const name = this.newChecklistName.trim();

    if (!name) return;

    try {
    const request: CreateChecklistRequest = {
      name,
      items: this.newChecklistItems(),
    };

    try {
      await this.service.createChecklist(request);
      this.toastService.success(`Mallen "${name}" har skapats.`);
      this.newChecklistItems.set([]);
      await this.continueAfterSave();
    } catch (error) {
      console.error('Kunde inte skapa checklistan', error);
      this.toastService.error('Kunde inte skapa mallen.');
    }
    await this.service.createChecklist(request);

    this.newChecklistItems.set([]);
    await this.continueAfterSave();
  } catch (error:any) {
    console.error('Kunde inte skapa checklist-mall:', error);

     if (error.status === 409) {
       this.errorMessage.set(`En checklista med namnet "${name}" finns redan.`);
     } else {
       this.errorMessage.set('Ett oväntat fel uppstod vid sparande.');
     }
   }
  }

  async continueAfterSave() {
    this.service.currentChecklist.set(null);
    if (this.embedded()) {
      this.saved.emit();
      this.close.emit();
    } else {
      this.router.navigate(['/checklists']);
    }
  }

  closeModal() {
    this.service.currentChecklist.set(null);
    this.close.emit();
  }
}
