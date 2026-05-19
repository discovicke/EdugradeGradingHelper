import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TextNoteComponent } from './components/text-note-component/text-note-component'

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, TextNoteComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('Client');
}
