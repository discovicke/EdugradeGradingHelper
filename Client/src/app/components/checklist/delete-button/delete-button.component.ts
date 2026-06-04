import {Component, inject, input, OnDestroy, output, signal} from '@angular/core';
import {CardItem} from '../../card/card.component';
import {ChecklistInstanceService} from '../../../services/checklist-instance.service';
import { PreviewStateService } from '../../../services/preview-state.service';
import { LucideTrash2, LucideX } from '@lucide/angular';


@Component({
  selector: 'app-delete-button',
  standalone: true,
  imports: [LucideTrash2, LucideX],
  templateUrl: './delete-button.component.html',
  styleUrl: './delete-button.component.scss',
  host: {
    '(click)': '$event.stopPropagation()',
    '(mousedown)': '$event.stopPropagation()',
    '(mouseup)': '$event.stopPropagation()'
  }
})
export class DeleteButtonComponent implements OnDestroy {
  private static activeInstance: DeleteButtonComponent | null = null;

  deleted = output<void>();
  private checklistInstanceService = inject(ChecklistInstanceService);
  private previewState = inject(PreviewStateService);

  item = input.required<CardItem>();

  isDeleteModalOpen = signal(false);
  modalError = signal('');
  isSubmitting = signal(false);

  ngOnDestroy() {
    if (DeleteButtonComponent.activeInstance === this) {
      DeleteButtonComponent.activeInstance = null;
    }
  }

  private forceCloseAll() {
    const hadOpenModal = this.isDeleteModalOpen();

    this.isDeleteModalOpen.set(false);
    this.modalError.set('');

    if(hadOpenModal) {
      this.setGlobalModalOpen(false);
    }

    if (DeleteButtonComponent.activeInstance === this) {
      DeleteButtonComponent.activeInstance = null;
    }
  }

  private setGlobalModalOpen(isOpen: boolean) {
    if (typeof document === 'undefined') {
      return;
    }

    document.documentElement.classList.toggle('edit-modal-open', isOpen);
  }

  openDeleteModal(event: Event): void {
    event.preventDefault();
    event.stopPropagation();
    DeleteButtonComponent.activeInstance?.forceCloseAll();
    DeleteButtonComponent.activeInstance = this;
    this.modalError.set('');
    this.isDeleteModalOpen.set(true);
    this.setGlobalModalOpen(true);
  }

  closeDeleteModal(event?: Event): void {
    event?.preventDefault();
    event?.stopPropagation();
    this.isDeleteModalOpen.set(false);
    this.modalError.set('');

    this.setGlobalModalOpen(false);

    if (DeleteButtonComponent.activeInstance === this) {
      DeleteButtonComponent.activeInstance = null;
    }
  }

  async confirmDelete(event: Event) {
    event.preventDefault();
    event.stopPropagation();

    const item = this.item();
    if (!item.id) return;

    this.isSubmitting.set(true);
    this.modalError.set('');

    try {
      await this.checklistInstanceService.deleteChecklistInstance(item.id);
      this.previewState.removeChecklistCard(item.id);
      this.deleted.emit();

      this.closeDeleteModal();
    } catch (error) {
      console.error('Kunde inte raderas:', error);
      this.modalError.set('Kunde inte radera objektet. Försök igen.');
    } finally {
      this.isSubmitting.set(false);
    }
  }

}
