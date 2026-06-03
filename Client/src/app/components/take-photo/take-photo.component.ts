import { Component, inject, signal } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { PreviewStateService } from '../../services/preview-state.service';
import { CardItem } from '../card/card.component';
import { LucideCamera } from '@lucide/angular';

@Component({
  selector: 'app-take-photo',
  imports: [LucideCamera],
  templateUrl: './take-photo.component.html',
  styleUrl: './take-photo.component.scss',
})
export class TakePhotoComponent {
  private readonly apiService = inject(ApiService);
  private readonly previewState = inject(PreviewStateService);

  readonly isUploading = signal(false);
  readonly uploadStatusMessage = signal('');

  async onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const selectedFile = input.files?.[0];

    if (!selectedFile) {
      return;
    }

    this.isUploading.set(true);
    this.uploadStatusMessage.set('Laddar upp fil...');

    try {
      const response = await this.apiService.uploadFile(selectedFile, this.previewState.selectedFolderId());
      const extension = this.getExtension(selectedFile.name);

      const newFileCard: CardItem = {
        title: selectedFile.name,
        type: 'file',
        extension,
        createdAt: response.createdAt,
        fileSize: this.formatFileSize(selectedFile.size),
      };

      this.previewState.prependFileCard(newFileCard);
      this.uploadStatusMessage.set('Uppladdning klar.');
    } catch (error) {
      console.error('Uppladdning misslyckades', error);
      this.uploadStatusMessage.set('Kunde inte ladda upp filen. Försök igen.');
    } finally {
      this.isUploading.set(false);
      input.value = '';
    }
  }

  private getExtension(fileName: string): string {
    const extension = fileName.split('.').pop();
    return extension?.toLowerCase() ?? 'file';
  }

  private formatFileSize(sizeInBytes: number): string {
    if (sizeInBytes < 1024) {
      return `${sizeInBytes} B`;
    }

    const sizeInKb = sizeInBytes / 1024;
    if (sizeInKb < 1024) {
      return `${sizeInKb.toFixed(1)} KB`;
    }

    const sizeInMb = sizeInKb / 1024;
    return `${sizeInMb.toFixed(1)} MB`;
  }
}
