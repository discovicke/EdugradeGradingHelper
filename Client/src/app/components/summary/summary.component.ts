import { Component, inject, input, signal, effect } from '@angular/core';
import { ApiService, ServerFile } from '../../services/api.service';
import { Card, CardItem } from '../card/card.component';
import { CommonModule } from '@angular/common';
import { output } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { PreviewDatePipe } from '../../pipes/preview-date.pipe';
import { LucideFolder, LucideSquareArrowRightExit } from '@lucide/angular';
import { ChecklistInstanceService } from '../../services/checklist-instance.service';
import { ChecklistInstance } from '../../models/checklist-instance-models';
import { DeleteButtonComponent } from '../checklist/delete-button/delete-button.component';

export interface FolderWithFiles {
  folderName: string;
  folderId: number;
  files: CardItem[];
  latestFileDate: number;
}

type FolderChecklistGroup = {
  folderId: number;
  folderName: string;
  items: CardItem[];
}

function parseUtcDate(value: string): Date {
  const hasTz = /[Zz]$/.test(value) || /[+-]\d{2}:\d{2}$/.test(value);
  return new Date(hasTz ? value : value + 'Z');
}

@Component({
  selector: 'app-summary',
  imports: [CommonModule, Card, LucideSquareArrowRightExit, LucideFolder, PreviewDatePipe, DeleteButtonComponent],
  templateUrl: './summary.component.html',
  styleUrl: './summary.component.scss',
})

export class SummaryComponent {
  fileClicked = output<CardItem>();
  checklistClicked = output<CardItem>();
  onFileClicked(file: CardItem) {
    if (file.extension !== 'log') {
      this.fileClicked.emit(file);
    }
  }
  onChecklistClicked(checklist: CardItem) {
    this.checklistClicked.emit(checklist);
  }
  private apiService = inject(ApiService);
  previewState = inject(PreviewStateService);
  private checklistService = inject(ChecklistInstanceService);

  parentPathLabel = this.previewState.parentPathLabel;


  folderStack = input<Array<{ id: number; name: string }>>([]);
  folderId = input<number | null>(null);
  refreshTrigger = input(0);

  folderChecklists = signal<FolderChecklistGroup[]>([]);
  folderChain = signal<FolderWithFiles[]>([]);
  isLoading = signal(true);

  constructor() {
    effect(() => {
      const id = this.folderId();
      void this.refreshTrigger();
      if (id === null) return;
      const label = this.folderStack().at(-1)?.name ?? 'Root';
      this.previewState.setParentPathLabel(label);

      this.loadChain();
      this.buildFolderChecklistMap(id);
    })
  }
  // Bygger och sorterar mappkedjan baserat på senaste filen i varje mapp, och uppdaterar sedan state när man navigerar
  private async loadChain(): Promise<void> {
    const id = this.folderId();
    try {
      if (id === null) return;
      const files = await this.apiService.getRelevantFilesForFolder(id);
      const sorted = [...files].sort((a, b) => parseUtcDate(a.createdAt).getTime() - parseUtcDate(b.createdAt).getTime());
      this.folderChain.set(
        sorted.map(file => ({
          folderId: file.parentId ?? 0,
          folderName: file.parentName ?? `Mapp ${file.parentName}`,
          files: [this.mapToCardItem(file)],
          latestFileDate: parseUtcDate(file.createdAt).getTime(),
        }))
      );
    } finally {
      this.isLoading.set(false);
    }
  }

  //Bygger checklistor om dom finns i existerande mapp nedåt och upp till sin root
  async buildFolderChecklistMap(folderId: number) {
    const relevantChecklists = await this.checklistService.getRelevantChecklistInstances(folderId);

    const folderOrder = relevantChecklists
      .map(x => x.folderId)
      .filter((v, i, arr) => arr.indexOf(v) === i);

    const map = new Map<number, FolderChecklistGroup>();
    for (const checklist of relevantChecklists) {
      const id = checklist.folderId;

      const existing = map.get(id);
      const card = this.mapChecklistInstanceToCard(checklist);
      if (existing) {
        map.set(id, {
          ...existing,
          items: [...existing.items, card],
        });
      } else {
        map.set(id, {
          folderId: id,
          folderName: checklist.folderName ?? 'Okänd mapp',
          items: [card],
        });
      }
    }
    const ordered = Array.from(map.values()).sort((a, b) =>
      folderOrder.indexOf(a.folderId) - folderOrder.indexOf(b.folderId)
    );

    this.folderChecklists.set(ordered);
  }

  //Kortet för checklistor i höra kolumnen
  private mapChecklistInstanceToCard(checklistInstance: ChecklistInstance): CardItem {
    return {
      id: checklistInstance.id,
      title: checklistInstance.name,
      type: 'checklist',
      checklistInstance,
    };
  }
  //Kortet för Filer i vänstra kolumnen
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

  onChecklistDeleted() {
    const id = this.folderId();
    if (id !== null) {
      this.buildFolderChecklistMap(id);
    }
  }
}

