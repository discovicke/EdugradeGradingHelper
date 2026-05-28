import { Component, inject, signal } from '@angular/core';
import { ChecklistService } from '../../../services/checklist.service';
import { FormsModule } from '@angular/forms';
import type { Checklist, ChecklistItem } from '../../../models/checklist.models';
import { CreateChecklistItemRequest, CreateChecklistRequest } from '../../../dtos/checklist.dtos';
import { Router } from '@angular/router';

@Component({
  selector: 'app-modify-checklist',
  imports: [FormsModule],
  templateUrl: './modify-checklist.component.html',
  styleUrl: './modify-checklist.component.scss',
})
export class ModifyChecklistComponent {
  service = inject(ChecklistService);
  router = inject(Router);

  currentChecklist = this.service.currentChecklist;
  showAddItemInput = signal(false);
  showConfirmation = signal(false);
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
      isCompleted: false,
      comments: [],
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
    await this.service.editChecklist(checklist, this.newChecklistItems());

    this.newChecklistItems.set([]);
    this.showConfirmation.set(true);
  }

  async onCreateChecklist() {
    const name = this.newChecklistName.trim();

    if (!name) return;

    const request: CreateChecklistRequest = {
      name,
      items: this.newChecklistItems(),
    };

    await this.service.createChecklist(request);

    this.newChecklistItems.set([]);
    this.showConfirmation.set(true);
  }

  async routeToMain() {
    this.service.currentChecklist.set(null);
    this.showConfirmation.set(false);
    this.router.navigate(['/checklists']);
  }
}
