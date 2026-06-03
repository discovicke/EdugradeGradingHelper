import { Injectable, signal } from '@angular/core';
import { CardItem } from '../components/card/card.component';


@Injectable({
  providedIn: 'root',
})
export class PreviewStateService {

  showFolder = signal(true);
  folderView = signal(<CardItem[]>([]));

  fileView = signal<CardItem[]>([]);
  checklistView = signal<CardItem[]>([]);
  selectedFolderId = signal<number | null>(null);
  isSummaryVisible = signal(false);

  addFolderCard(folder: CardItem) {
    this.folderView.update((folders) => [...folders, folder]);
  }

  prependFileCard(file: CardItem) {
    this.fileView.update((files) => [file, ...files]);
  }

  addQuickLogFile(noteText: string) {
    const trimmedNote = noteText.trim();
    if (!trimmedNote) {
      return;
    }

    const newQuickLog: CardItem = {
      title: trimmedNote,
      type: 'file',
      extension: 'log',
      createdAt: new Date(),
    };

    this.prependFileCard(newQuickLog);
  }

  removeFileCard(id: number) {
    this.fileView.update((files) => files.filter((f) => f.id !== id));
  }

  removeFolderCard(id: number) {
    this.folderView.update((folders) => folders.filter((f) => f.id !== id));
  }

  removeChecklistCard(id: number) {
    this.checklistView.update((checklists) => checklists.filter((c) => c.id !== id));
  }


  updateFileName(id: number, newName: string){
    this.fileView.update(files =>
      files.map(f => f.id === id ? { ...f, title: newName} : f)
    );
  }
  updateFolderName(id: number, newName: string){
    this.folderView.update(folder =>
      folder.map(f => f.id === id ? { ...f, title: newName} : f)
    );
  }

  toggleSummary(isOpen: boolean) {
    this.isSummaryVisible.set(isOpen);
  }

  // För att hålla koll på den aktuella sökvägen i sammanställningen, hämtar den i summary.ts
  private parentPathLabelSignal = signal<string>('');

  setParentPathLabel(label: string) {
    this.parentPathLabelSignal.set(label);
  }
  readonly parentPathLabel = this.parentPathLabelSignal.asReadonly();

}
