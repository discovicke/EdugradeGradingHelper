import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TextNoteComponent } from './components/text-note-component/text-note-component'
import { Quickaction } from './components/quickaction/quickaction';
import {Card} from './components/card/card';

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
}
