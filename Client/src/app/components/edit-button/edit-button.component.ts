import { Component, inject, input, signal, HostListener, ElementRef, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideEllipsis, LucideX } from '@lucide/angular';
import { ApiService } from '../../services/api.service';
import { PreviewStateService } from '../../services/preview-state.service';
import { CardItem } from '../card/card.component';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-edit-button',
  standalone: true,
  imports: [CommonModule, LucideEllipsis, LucideX],
  templateUrl: './edit-button.component.html',
  styleUrl: './edit-button.component.scss',
  host: {
    '(click)': '$event.stopPropagation()',
    '(mousedown)': '$event.stopPropagation()',
    '(mouseup)': '$event.stopPropagation()'
  }
})
export class EditButtonComponent implements OnDestroy {
  private static activeInstance: EditButtonComponent | null = null;

  private apiService = inject(ApiService);
  private previewState = inject(PreviewStateService);
  private elementRef = inject(ElementRef);
  private toastService = inject(ToastService);

  // för 'item' (CardItem) så vi vet att det är cardItem vi ska redigera
  item = input.required<CardItem>();

  //  för att hålla koll på om menyn är öppen eller stängd (isMenuOpen)
  isMenuOpen = signal(false);
  isRenameModalOpen = signal(false);
  isDeleteModalOpen = signal(false);
  renameValue = signal('');
  modalError = signal('');
  isSubmitting = signal(false);

  toggleMenu(event: Event) {
    event.preventDefault();
    event.stopPropagation(); // gör så att man inte råkar öppna mappen när man klicka på knappen

    const willOpen = !this.isMenuOpen();

    if (willOpen) {
      EditButtonComponent.activeInstance?.forceCloseAll();
      EditButtonComponent.activeInstance = this;
      this.isMenuOpen.set(true);
      return;
    }

    this.forceCloseAll();
  }

  //
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    // Kör bara logiken OM menyn faktiskt är öppen
    if (!this.isMenuOpen()) return;

    const clickInside = this.elementRef.nativeElement.contains(event.target);
    if (!clickInside) {
      this.forceCloseAll();
    }
  }

  ngOnDestroy() {
    if (EditButtonComponent.activeInstance === this) {
      EditButtonComponent.activeInstance = null;
    }

    if (this.isRenameModalOpen() || this.isDeleteModalOpen()) {
      this.setGlobalModalOpen(false);
    }
  }

  private forceCloseAll() {
    const hadOpenModal = this.isRenameModalOpen() || this.isDeleteModalOpen();

    this.isMenuOpen.set(false);
    this.isRenameModalOpen.set(false);
    this.isDeleteModalOpen.set(false);
    this.modalError.set('');

    if (hadOpenModal) {
      this.setGlobalModalOpen(false);
    }

    if (EditButtonComponent.activeInstance === this) {
      EditButtonComponent.activeInstance = null;
    }
  }

  private setGlobalModalOpen(isOpen: boolean) {
    if (typeof document === 'undefined') {
      return;
    }

    document.documentElement.classList.toggle('edit-modal-open', isOpen);
  }
  // Öppna en prompt/dialog, anropa API och uppdatera PreviewState
  openRenameModal(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    EditButtonComponent.activeInstance?.forceCloseAll();
    EditButtonComponent.activeInstance = this;
    this.renameValue.set(this.item().title);
    this.modalError.set('');
    this.isRenameModalOpen.set(true);
    this.isMenuOpen.set(false);
    this.setGlobalModalOpen(true);
  }

  closeRenameModal(event?: Event) {
    event?.preventDefault();
    event?.stopPropagation();
    this.isRenameModalOpen.set(false);
    this.modalError.set('');

    if (!this.isDeleteModalOpen()) {
      this.setGlobalModalOpen(false);
    }

    if (!this.isDeleteModalOpen() && !this.isMenuOpen() && EditButtonComponent.activeInstance === this) {
      EditButtonComponent.activeInstance = null;
    }
  }

  async submitRename(event: Event) {
    event.preventDefault();
    event.stopPropagation();

    const item = this.item();
    if (!item.id) return;

    const trimmedName = this.renameValue().trim();
    if (!trimmedName) {
      this.modalError.set('Ange ett namn innan du sparar.');
      return;
    }

    if (trimmedName === item.title) {
      this.closeRenameModal();
      return;
    }

    this.isSubmitting.set(true);
    this.modalError.set('');

    try {
      if (item.type === 'file') {
        await this.apiService.updateFileName(item.id, trimmedName);
        this.previewState.updateFileName(item.id, trimmedName);
      } else {
        await this.apiService.updateFolderName(item.id, trimmedName);
        this.previewState.updateFolderName(item.id, trimmedName);
      }

      this.toastService.success('Namnet har uppdaterats.');
      this.closeRenameModal();
    } catch (error) {
      console.error('Kunde inte uppdatera namn:', error);
      this.modalError.set('Kunde inte spara ändringen. Försök igen.');
      this.toastService.error('Kunde inte uppdatera namnet.');
    } finally {
      this.isSubmitting.set(false);
    }
  }

  openDeleteModal(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    EditButtonComponent.activeInstance?.forceCloseAll();
    EditButtonComponent.activeInstance = this;
    this.modalError.set('');
    this.isDeleteModalOpen.set(true);
    this.isMenuOpen.set(false);
    this.setGlobalModalOpen(true);
  }

  closeDeleteModal(event?: Event) {
    event?.preventDefault();
    event?.stopPropagation();
    this.isDeleteModalOpen.set(false);
    this.modalError.set('');

    if (!this.isRenameModalOpen()) {
      this.setGlobalModalOpen(false);
    }

    if (!this.isRenameModalOpen() && !this.isMenuOpen() && EditButtonComponent.activeInstance === this) {
      EditButtonComponent.activeInstance = null;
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
      if (item.type === 'file') {
        await this.apiService.deleteFile(item.id);
        this.previewState.removeFileCard(item.id);
      } else {
        await this.apiService.deleteFolder(item.id);
        this.previewState.removeFolderCard(item.id);
      }

      this.toastService.success(`${item.type === 'file' ? 'Filen' : 'Mappen'} har raderats.`);
      this.closeDeleteModal();
    } catch (error) {
      console.error('Kunder inte raderas:', error);
      this.modalError.set('Kunde inte radera objektet. Försök igen.');
      this.toastService.error('Kunde inte radera objektet.');
    } finally {
      this.isSubmitting.set(false);
    }
  }
}
