import { Injectable, signal } from '@angular/core';
import { CardItem } from '../components/card/card.component';


@Injectable({
  providedIn: 'root',
})
export class PreviewStateService {

  showFolder = signal(true);

  folderView = signal(<CardItem[]>([]));

  fileView = signal<CardItem[]>([]);

  timeLineView = signal('');

  addQuickLogFile(noteText: string) {
    const trimmedNote = noteText.trim();
    if (!trimmedNote) {
      return;
    }

    const newQuickLog: CardItem = {
      title: 'Snabbkommentar',
      description: trimmedNote,
      type: 'file',
      extension: 'log',
      createdAt: new Date(),
    };

    this.fileView.update((files) => [newQuickLog, ...files]);
  }
}
