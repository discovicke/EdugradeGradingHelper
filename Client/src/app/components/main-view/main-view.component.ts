import { Component, inject } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { Card, CardItem } from '../card/card.component';

@Component({
  selector: 'app-main-view.component',
  imports: [Card],
  templateUrl: './main-view.component.html',
  styleUrl: './main-view.component.scss',
})
export class MainViewComponent {

  previewState = inject(PreviewStateService);

  foldersShown = this.previewState.showFolder;
  folderView = this.previewState.folderView;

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

  cardOne: CardItem = {
    title: 'Mapp 1',
    type: 'folder'
  };

  cardTwo: CardItem = {
    title: 'Mapp 2',
    type: 'folder'
  };

  ngOnInit() {
    this.previewState.folderView.set([this.cardOne, this.cardTwo]);
  }
  showFolders() {
    this.previewState.showFolder.set(true);
  }

  hideFolders() {
    this.previewState.showFolder.set(false);
  }

  openFolder(fileName: any) {
    //TODO: klickevent finns inte kopplat i html efter att kortkomponent lagts in istället för mockdata
    console.log(`${fileName} är öppnad`);
  }

  openFile(file: any) {
    console.log(`Filen ${file.name} är öppnad`);
  }

}
