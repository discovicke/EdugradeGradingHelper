import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('Client');
  //isOpen = signal(false);

  protected handleDirectoryCreated(name: string) {
    console.log('Directory created: ', name)
  }

  // openQuickActions() {
  //  this.isOpen.set(true);
  // }

}
