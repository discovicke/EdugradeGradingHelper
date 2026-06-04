import { Component, inject, input, signal, effect } from '@angular/core';
import { ApiService, ServerFile } from '../../services/api.service';
import { Card, CardItem } from '../card/card.component';
import { CommonModule } from '@angular/common';
import { output } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { PreviewDatePipe } from '../../pipes/preview-date.pipe';
import { LucideSquareArrowRightExit } from '@lucide/angular';

export interface FolderWithFiles {
  folderName: string;
  folderId: number;
  files: CardItem[];
  latestFileDate: number;
}



@Component({
  selector: 'app-summary',
  imports: [CommonModule, Card, LucideSquareArrowRightExit, PreviewDatePipe],
  templateUrl: './summary.component.html',
  styleUrl: './summary.component.scss',
})
export class SummaryComponent {
  fileClicked = output<CardItem>();
  onFileClicked(file: CardItem) {
    if (file.extension !== 'log') {
      this.fileClicked.emit(file);
    }
  }
  private apiService = inject(ApiService);
  previewState = inject(PreviewStateService);

  parentPathLabel = this.previewState.parentPathLabel;

  folderStack = input<Array<{ id: number; name: string }>>([]);
  folderId = input<number | null>(null);

  folderChain = signal<FolderWithFiles[]>([]);
  isLoading = signal(true);

  constructor() {
    effect(() => {
      const id = this.folderId();
      if (id === null) return;
      const label = this.folderStack().at(-1)?.name ?? 'Root';
      this.previewState.setParentPathLabel(label);

      void this.loadChain();
    })
  }
  // Bygger och sorterar mappkedjan baserat på senaste filen i varje mapp, och uppdaterar sedan state när man navigerar
  private async loadChain(): Promise<void> {
    const id = this.folderId();
    try {
      if (id === null) return;
      const files = await this.apiService.getRelevantFilesForFolder(id);
      const sorted = [...files].sort((a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime());
      this.folderChain.set(
        sorted.map(file => ({
          folderId: file.parentId ?? 0,
          folderName: file.parentName ?? `Mapp ${file.parentName}`,
          files: [this.mapToCardItem(file)],
          latestFileDate: new Date(file.createdAt).getTime(),
        }))
      );
    } finally {
      this.isLoading.set(false);
    }
  }
  private mapToCardItem(file: | ServerFile): CardItem {
    return {
      id: file.id,
      parentId: file.parentId,
      title: file.name,
      type: 'file',
      extension: file.name.split('.').pop()?.toLowerCase() ?? 'file',
      createdAt: file.createdAt,


    }
  }
  closeSummary() {
    this.previewState.toggleSummary(false);
  }

}
