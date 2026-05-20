import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TextNoteComponent } from './components/text-note-component/text-note-component'
import { Quickaction } from './components/quickaction/quickaction';
import {Card, CardItem} from './components/card/card';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Quickaction, TextNoteComponent, Card],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('Client');
  isQuickActionOpen = signal(false);

  protected handleDirectoryCreated(name: string) {
    console.log('Directory created: ', name)
  }

  openQuickActions() {
    this.isQuickActionOpen.set(true);
  }

  items: CardItem[] = [
    {
      title: 'Grupp 1',
      description: 'Lisa A, Pelle B',
      type: 'folder'
    },
    {
      title: 'Grupp 2',
      description: 'Olof P, Torbjörn F',
      type: 'folder'
    },
    {
      title: 'LäggerKabel1.jpg',
      fileSize: '2.4mb',
      type: 'file',
      extension: 'jpg',
      createdAt: new Date('2026-05-20')
    },
    {
      title: 'Riskbedömning.pdf',
      fileSize: '1.2mb',
      type: 'file',
      extension: 'pdf',
      createdAt: new Date('2026-05-19')
    },
    {
      title: 'Snabbkommentar',
      description: 'Lisa slog Pelle med en slang i bakhuvudet, Olof & Torbjörn diskuterar politik på lunchen',
      type: 'file',
      extension: 'log',
      createdAt: new Date('2026-05-18')
    }
  ];
}
