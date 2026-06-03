import { Component, inject } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { LucideCamera } from '@lucide/angular';
import { UploadQueueService } from '../../services/upload-queue.service';

@Component({
  selector: 'app-take-photo',
  imports: [LucideCamera],
  templateUrl: './take-photo.component.html',
  styleUrl: './take-photo.component.scss',
})
export class TakePhotoComponent {
  private readonly previewState = inject(PreviewStateService);
  private readonly uploadQueueService = inject(UploadQueueService);

  async onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const selectedFile = input.files?.[0];
    input.value = '';

    if (!selectedFile) return;

    const folderId = this.previewState.selectedFolderId();
    const fileView = this.previewState.fileView();

    const existing = fileView.find(f => f.title === selectedFile.name);
    if (existing?.id) {
      const autoName = this.generateAutoName(selectedFile.name, fileView);
      const renamedFile = new File([selectedFile], autoName, { type: selectedFile.type });
      this.uploadQueueService.enqueueFile(renamedFile, folderId);
      return;
    }

    this.uploadQueueService.enqueueFile(selectedFile, folderId);
  }

  private generateAutoName(originalName: string, fileView: { title: string }[]): string {
    const lastDotIndex = originalName.lastIndexOf('.');
    if (lastDotIndex === -1) {
      let counter = 1;
      let newName = `${originalName} (${counter})`;
      while (fileView.some(f => f.title === newName)) {
        counter++;
        newName = `${originalName} (${counter})`;
      }
      return newName;
    }

    const baseName = originalName.substring(0, lastDotIndex);
    const ext = originalName.substring(lastDotIndex);
    let counter = 1;
    let newName = `${baseName} (${counter})${ext}`;

    while (fileView.some(f => f.title === newName)) {
      counter++;
      newName = `${baseName} (${counter})${ext}`;
    }

    return newName;
  }
}
