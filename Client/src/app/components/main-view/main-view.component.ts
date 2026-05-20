import { Component, inject } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';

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

  mockFiles = [
    {
      name: 'Lisas riskbedömning',
      type: 'pdf',
      icon: '📄',
      date: '2024-06-01',
    },
    {
      name: 'Pelle fixar kabelbrott',
      type: 'jpg',
      icon: '📷',
      date: '2024-06-02',
    },
    {
      name: 'Nisses inspektion',
      type: 'anteckning',
      icon: '🗒️',
      date: '2024-06-03',
    }
  ]

  sortedFiles = this.mockFiles.sort((a, b) =>
    new Date(b.date).getTime() - new Date(a.date).getTime());

  showFolders() {
    this.previewState.showFolder.set(true);
  }

  hideFolders() {
    this.previewState.showFolder.set(false);
  }

  openFolder(fileName: any) {
    console.log(`${fileName} är öppnad`);
  }

  openFile(file: any) {
    console.log(`Filen ${file.name} är öppnad`);
  }

}
