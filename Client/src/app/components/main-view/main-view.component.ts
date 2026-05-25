import { Component, inject, signal } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { Card, CardItem } from '../card/card.component';
import { TextNoteComponent } from '../text-note/text-note.component';
import { Quickaction } from '../quick-action/quick-action.component';
import { TakePhotoComponent } from '../take-photo/take-photo.component';
import { SearchbarComponent } from '../searchbar/searchbar.component';

@Component({
  selector: 'app-main-view.component',
  imports: [Card, TextNoteComponent, Quickaction, SearchbarComponent, TakePhotoComponent],
  templateUrl: './main-view.component.html',
  styleUrl: './main-view.component.scss',
})
export class MainViewComponent {

  previewState = inject(PreviewStateService);
  isQuickActionOpen = signal(false);

  foldersShown = this.previewState.showFolder;
  folderView = this.previewState.folderView;
  fileView = this.previewState.fileView;

  cardOne: CardItem = {
    title: 'Grupp 1',
    description: "Lisa A, Pelle B",
    type: 'folder'
  };

  cardTwo: CardItem = {
    title: 'Grupp 2',
    description: "Torbjörn F, Olof P",
    type: 'folder'
  };

  fileOne: CardItem = {
    title: 'LäggerKabel1.jpg',
    type: 'file',
    extension: 'jpg',
    fileSize: '2.4 MB',
    createdAt: 'IDAG 10:24'
  };

  fileTwo: CardItem = {
    title: 'Riskbedömning.pdf',
    type: 'file',
    extension: 'pdf',
    fileSize: '1.2 MB',
    createdAt: 'IGÅR'
  };

  fileThree: CardItem = {
    title: 'Snabbkommentar',
    type: 'file',
    extension: 'log',
    description: 'Lisa slog Pelle med en slang i bakhuvudet, Olof & Torbjörn diskuterar politik på lunchen',
    createdAt: '2 DAGAR SEN'
  };

  ngOnInit() {
    this.previewState.folderView.set([this.cardOne, this.cardTwo]);
    this.previewState.fileView.set([this.fileOne, this.fileTwo, this.fileThree]);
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

  openFile(fileTitle: string) {
    console.log(`Filen ${fileTitle} är öppnad`);
  }

  openQuickActions() {
    this.isQuickActionOpen.set(true);
  }

  handleDirectoryCreated(name: string) {
    console.log(name);
  }
}
