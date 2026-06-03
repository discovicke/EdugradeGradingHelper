import { Component, inject, signal } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { PreviewStateService } from '../../services/preview-state.service';
import { CardItem } from '../card/card.component';
import { LucideCamera } from '@lucide/angular';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-take-photo',
  imports: [LucideCamera],
  templateUrl: './take-photo.component.html',
  styleUrl: './take-photo.component.scss',
})
export class TakePhotoComponent {
  private readonly apiService = inject(ApiService);
  private readonly previewState = inject(PreviewStateService);
  private readonly toastService = inject(ToastService);

  readonly isUploading = signal(false);

  async onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const selectedFile = input.files?.[0];

    if (!selectedFile) {
      return;
    }

    this.isUploading.set(true);
    const toastId = this.toastService.startUpload(selectedFile.name);

    try {
      this.toastService.updateUploadProgress(toastId, 40);
      const response = await this.apiService.uploadFile(selectedFile, this.previewState.selectedFolderId());
      this.toastService.updateUploadProgress(toastId, 100);

      const extension = this.getExtension(selectedFile.name);

      const newFileCard: CardItem = {
        title: selectedFile.name,
        type: 'file',
        extension,
        createdAt: response.createdAt,
        fileSize: this.formatFileSize(selectedFile.size),
      };

      this.previewState.prependFileCard(newFileCard);
      this.toastService.finishUpload(toastId, true);
    } catch (error) {
      console.error('Uppladdning misslyckades', error);
      this.toastService.finishUpload(toastId, false);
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
