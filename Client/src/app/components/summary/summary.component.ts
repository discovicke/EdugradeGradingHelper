import { Component, inject, input, signal, effect } from '@angular/core';
import { ApiService, Folder, ServerFile } from '../../services/api.service';
import { Card, CardItem } from '../card/card.component';
import { CommonModule } from '@angular/common';
import { output } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { ChecklistInstanceService } from '../../services/checklist-instance.service';
import { ChecklistInstance } from '../../models/checklist-instance-models';

export interface FolderWithFiles {
  folderName: string;
  folderId: number;
  files: CardItem[];
  latestFileDate: number;
}

@Component({
  selector: 'app-summary',
  imports: [CommonModule, Card],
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
  private checklistService = inject(ChecklistInstanceService);

  parentPathLabel = this.previewState.parentPathLabel;

  // folderChecklists = signal<Map<number, ChecklistInstance[]>>(new Map());
  folderChecklists = new Map<Folder, CardItem[]>();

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
      void this.buildFolderChecklistMap(id);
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

  //Skapa en tom dictionary för mappning av mapp-id till checklisteinstanser.
  async buildFolderChecklistMap(folderId: number) {

    const children = await this.getFolderChildrenForCurrentFolder(folderId);
    const currentFolder = await this.apiService.getFolderById(folderId);

    const folders: Folder[] = [
      currentFolder, ...children,
    ];

    for (const folder of folders) {
      const checklistInstances = await this.getChecklistInstancesForFolder(folder.id);

      if (!checklistInstances || checklistInstances.length === 0) {
        this.folderChecklists.set(folder, []);
        continue;
      }

      const cardItems = checklistInstances.map(instance => {
        return this.mapChecklistInstanceToCard(instance);
      });
      this.folderChecklists.set(folder, cardItems);
    }
  }
  //TODO: Metod som lägger ihop aktuell mapp-id + alla barnmappars-id och mappar dessa mot alla checkliste-
  //instanser som varje mapp har. Ska returnera en dictionary där varje mapp-id är en nyckel och värdet är en array av checklisteinstanser som tillhör den mappen. 
  //uppdatera den tomma dictionaryn med denna data.

  //Hämtar barnmappar för aktuell mapp.

  async getFolderChildrenForCurrentFolder(folderId: number) {
    if (folderId === null) return [];

    const children = await this.apiService.getFolderChildren(folderId);
    return children;
  }

  //Hämtar checklistinstanser för aktuell mapp.
  async getChecklistInstancesForFolder(folderId: number) {
    if (!folderId) return [];
    const checklistInstances = await this.checklistService.getChecklistInstances();
    return checklistInstances.filter(instance => instance.folderId === folderId);
  }

  private mapChecklistInstanceToCard(checklistInstance: ChecklistInstance): CardItem {
    return {
      id: checklistInstance.id,
      title: checklistInstance.name,
      type: 'checklist',
      checklistInstance,
    };
  }

}

