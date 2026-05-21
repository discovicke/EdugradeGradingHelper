import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Quickaction } from './components/quick-action/quick-action.component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Quickaction],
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
