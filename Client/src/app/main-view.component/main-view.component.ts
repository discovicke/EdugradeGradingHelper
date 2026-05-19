import { Component, inject } from '@angular/core';
import { PreviewStateService } from '../preview-state.service';

@Component({
  selector: 'app-main-view.component',
  imports: [],
  templateUrl: './main-view.component.html',
  styleUrl: './main-view.component.scss',
})
export class MainViewComponent {

  previewState = inject(PreviewStateService);

  folderView = this.previewState.showFolder;
  timeLineView = this.previewState.timeLineView;

  mockFolders = [
    {
      name: 'Mapp 1',
      description: 'Pelle och Lisa',
    },
    {
      name: 'Mapp 2',
      description: 'Nisse och Elsa',
    }
  ];

  showFolders() {
    this.previewState.showFolder.set(true);
  }

  hideFolders() {
    this.previewState.showFolder.set(false);
  }

}
