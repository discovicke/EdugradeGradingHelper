import { Component, effect, inject, input, OnInit, output, signal, HostListener } from '@angular/core';
import {ChecklistService} from '../../../services/checklist.service';
import {PreviewStateService} from '../../../services/preview-state.service';
import {Checklist} from '../../../models/checklist.models';
import {CreateChecklistInstanceRequest} from '../../../dtos/checklist-instance.dtos';
import {ChecklistInstanceService} from '../../../services/checklist-instance.service';
import { AddCardComponent } from '../../add-card/add-card.component';
import { ToastService } from '../../../services/toast.service';
import { LucideEllipsis, LucidePlus, LucideX } from '@lucide/angular';

@Component({
  selector: 'app-add-checklist-to-folder',
  imports: [AddCardComponent, LucideEllipsis, LucidePlus, LucideX],
  templateUrl: './add-checklist-to-folder.component.html',
  styleUrl: './add-checklist-to-folder.component.scss',
})
export class AddChecklistToFolderComponent implements OnInit {
  checklistService = inject(ChecklistService);
  previewState = inject(PreviewStateService);
  checklistInstanceService = inject(ChecklistInstanceService);
  toastService = inject(ToastService);

  showChecklists = signal(false);

  constructor() {
    effect(() => {
      if (this.autoOpenRequest() > 0) {
        this.showChecklists.set(true);
      }
    });
  }
  checklists = this.checklistService.checklists;
  triggerVariant = input<'button' | 'card'>('button');
  triggerLabel = input('Lägg till checklista');
  createTemplate = output<void>();
  editTemplate = output<void>();
  autoOpenRequest = input<number>(0);
  isSubmitting = signal(false);

  openMenuId = signal<number | null>(null);
  templateToDelete = signal<Checklist | null>(null);

  async ngOnInit() {
    await this.checklistService.getChecklists();
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (this.openMenuId() === null) return;
    const target = event.target as HTMLElement;
    if (!target.closest('.template-menu-container')) {
      this.openMenuId.set(null);
    }
  }

  toggleMenu(checklist: Checklist, event: Event) {
    event.stopPropagation();
    if (this.openMenuId() === checklist.id) {
      this.openMenuId.set(null);
    } else {
      this.openMenuId.set(checklist.id);
    }
  }

  openDeleteConfirmation(checklist: Checklist, event: Event) {
    event.stopPropagation();
    this.templateToDelete.set(checklist);
  }

  async confirmDelete() {
    const template = this.templateToDelete();
    if (!template) return;

    this.isSubmitting.set(true);
    try {
      await this.checklistService.deleteChecklist(template.id);
      this.toastService.success(`Mallen "${template.name}" har raderats.`);
      this.closeDeleteConfirmation();
    } catch (error) {
      console.error('Kunde inte radera checklistan', error);
      this.toastService.error('Kunde inte radera mallen.');
    } finally {
      this.isSubmitting.set(false);
    }
  }

  closeDeleteConfirmation() {
    this.templateToDelete.set(null);
    this.openMenuId.set(null);
  }

  editChecklist(checklist: Checklist, event: Event) {
    event.stopPropagation();
    this.checklistService.currentChecklist.set(checklist);
    this.closeModal();
    this.editTemplate.emit();
  }

  async addChecklistToFolder(checklist: Checklist) {
    if (this.isSubmitting()) {
      return;
    }

    const currentFolderId = this.previewState.selectedFolderId();

    if (!currentFolderId) {
      this.toastService.error('Välj en mapp innan du lägger till en checklista.');
      return;
    }

    this.isSubmitting.set(true);

    try {
    const instance: CreateChecklistInstanceRequest = {
      checklistId: checklist.id,
      folderId: currentFolderId,
    };
      await this.checklistInstanceService.createChecklistInstance(instance);
      this.toastService.success(`Checklistan "${checklist.name}" har lagts till i mappen.`);
      this.closeModal();
    } catch (error) {
      console.error('Kunde inte länka checklistan till mappen', error);
      this.toastService.error('Kunde inte lägga till checklistan.');
    } finally {
      this.isSubmitting.set(false);
    }
  }
    } catch (error:any) {

    console.error('Kunde inte länka checklistan till mappen', error);

       if (error.status === 409) {
         this.errorMessage.set('Denna checklista finns redan i mappen.');
       } else if (error.status === 400) {
         this.errorMessage.set('Ogiltig begäran. Kontrollera att allt är rätt ifyllt.');
       } else {
         this.errorMessage.set('Ett oväntat fel uppstod. Försök igen senare.');
       }
     } finally {
       this.isSubmitting.set(false);
     }
   }

  openCreateTemplate() {
    this.closeModal();
    this.createTemplate.emit();
  }

  closeModal() {
    this.showChecklists.set(false);
    this.openMenuId.set(null);
  }
}
