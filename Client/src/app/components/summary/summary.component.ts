import { Component, inject, input, signal } from '@angular/core';
import { ApiService, Folder, ServerFile } from '../../services/api.service';
import { Card, CardItem } from '../card/card.component';
import { CommonModule } from '@angular/common';

export interface FolderWithFiles {
  folder: Folder;
  files: CardItem[];
  subFolders?: CardItem[];
}

import { PreviewStateService } from '../../services/preview-state.service';

@Component({
  selector: 'app-summary',
  imports: [CommonModule, Card],
  templateUrl: './summary.component.html',
  styleUrl: './summary.component.scss',
})
export class SummaryComponent {
  private apiService = inject(ApiService);

  // folderId = input.required<number>(); // mappen användaren är i

  folderId = input<number | null>(null);

  folderChain = signal<FolderWithFiles[]>([]);
  isLoading = signal(true);

  async ngOnInit(): Promise<void> {
    console.log('SummaryComponent', this.folderId());
    const id = this.folderId();
    if (id === null) return; // visa ingenting i root
    console.log('folderId är null, avbryter');
    await this.loadChain();
  }

  private async loadChain(): Promise<void> {
    const id = this.folderId();
    try {
      if (id === null) return;
      const chain = await this.apiService.getFolderChainWithFiles(id);
      this.folderChain.set(
        chain.map(({ folder, files, subFolders }) => ({
          folder,
          files: files.map(file => this.mapToCardItem(file)),
          subFolders: subFolders.map(f => ({
            id: f.id,
            parentId: f.parentId,
            title: f.name,
            type: 'folder' as const
          }))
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
  previewState = inject(PreviewStateService);
  closeSummary() {
    this.previewState.toggleSummary(false);
  }

}
