import { Component, inject, signal } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { Card, CardItem } from '../card/card.component';
import { TextNoteComponent } from '../text-note/text-note.component';
import { Quickaction } from '../quick-action/quick-action.component';
import { TakePhotoComponent } from '../take-photo/take-photo.component';
import { SearchbarComponent } from '../searchbar/searchbar.component';
import { ApiService, Folder, ServerFile } from '../../services/api.service';

@Component({
  selector: 'app-main-view.component',
  imports: [Card, TextNoteComponent, Quickaction, SearchbarComponent, TakePhotoComponent],
  templateUrl: './main-view.component.html',
  styleUrl: './main-view.component.scss',
})
export class MainViewComponent {

  previewState = inject(PreviewStateService);
  apiService = inject(ApiService);
  isQuickActionOpen = signal(false);

  foldersShown = this.previewState.showFolder;
  folderView = this.previewState.folderView;
  fileView = this.previewState.fileView;

  async ngOnInit() {
    await Promise.all([
      this.loadRootFolders(),
      this.loadFiles(),
    ]);
  }

  private async loadRootFolders() {
    try {
      const folders = await this.apiService.getRootFolders();
      this.previewState.folderView.set(folders.map((folder) => this.mapFolderToCard(folder)));
    } catch (error) {
      console.error('Kunde inte hämta mappar', error);
      this.previewState.folderView.set([]);
    }
  }

  private async loadFiles() {
    try {
      const files = await this.apiService.getAllFiles();
      const mappedFiles = files
        .map((file) => this.mapFileToCard(file))
        .sort((a, b) => new Date(b.createdAt ?? 0).getTime() - new Date(a.createdAt ?? 0).getTime());

      this.previewState.fileView.set(mappedFiles);
    } catch (error) {
      console.error('Kunde inte hämta filer', error);
      this.previewState.fileView.set([]);
    }
  }

  private mapFolderToCard(folder: Folder): CardItem {
    return {
      title: folder.name,
      type: 'folder',
    };
  }

  private mapFileToCard(file: ServerFile): CardItem {
    const extension = file.name?.split('.').pop()?.toLowerCase() ?? 'file';

    return {
      title: file.name,
      type: 'file',
      extension,
      createdAt: file.createdAt,
    };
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
