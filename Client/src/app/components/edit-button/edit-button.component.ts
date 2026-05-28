import { Component, inject, input, signal, HostListener, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { PreviewStateService } from '../../services/preview-state.service';
import { CardItem } from '../card/card.component';

@Component({
  selector: 'app-edit-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './edit-button.component.html',
  styleUrl: './edit-button.component.scss',
})
export class EditButtonComponent {
  private apiService = inject(ApiService);
  private previewState = inject(PreviewStateService);
  private elementRef = inject(ElementRef);

  // för 'item' (CardItem) så vi vet att det är cardItem vi ska redigera
  item = input.required<CardItem>();

  //  för att hålla koll på om menyn är öppen eller stängd (isMenuOpen)
  isMenuOpen = signal(false);

  toggleMenu(event: Event) {
    event.stopPropagation(); // gör så att man inte råkar öppna mappen när man klicka på knappen
    this.isMenuOpen.update((open) => !open);
  }

  //
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    // Kör bara logiken OM menyn faktiskt är öppen
    if (!this.isMenuOpen()) return;

    const clickInside = this.elementRef.nativeElement.contains(event.target);
    if (!clickInside) {
      this.isMenuOpen.set(false);
    }
  }
  //  öppna en prompt/dialog, anropa API och uppdatera PreviewState

  async editName() {
    const item = this.item();
    if (!item.id) return;

    const newName = prompt('Ange nytt namn:', item.title);

    // Fortsätt bara om användaren skrev ett namn och det är annorlunda än det gamla
    if (newName && newName.trim() !== item.title) {
      try {
        const trimmedName = newName.trim();

        if (item.type === 'file') {
          await this.apiService.updateFileName(item.id, trimmedName);
          this.previewState.updateFileName(item.id, trimmedName);
        } else {
          await this.apiService.updateFolderName(item.id, trimmedName);
          this.previewState.updateFolderName(item.id, trimmedName);
        }

        console.log('Namnet har uppdaterats!');
      } catch (error) {
        console.error('Kunde inte uppdatera namn:', error);
        alert('Ett fel uppstod när namnet skulle ändras.');
      }
    }
    this.isMenuOpen.set(false);
  }

  //  visa bekräftelse, anropa API och ta bort från PreviewState

  async deleteItem() {
    const item = this.item();
    if (!item.id) return;

    if (confirm(`Är du säker på att du vill radera ${item.title}?`)) {
      try {
        if (item.type === 'file') {
          await this.apiService.deleteFile(item.id!);
          this.previewState.removeFileCard(item.id);
        } else {
          await this.apiService.deleteFolder(item.id!);
          this.previewState.removeFolderCard(item.id);
          console.log('Radering lyckades!');
        }
      } catch (error) {
        console.error('Kunder inte raderas:', error);
        alert('Ett fel uppstod vid radering.');
      }
    }
    this.isMenuOpen.set(false);
  }
}
