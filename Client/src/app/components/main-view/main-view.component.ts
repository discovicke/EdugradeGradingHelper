import { Component, computed, inject, signal } from '@angular/core';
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
  folderStack = signal<Array<{ id: number; name: string }>>([]);
  canGoBack = computed(() => this.folderStack().length > 0);

  foldersShown = this.previewState.showFolder;
  folderView = this.previewState.folderView;
  fileView = this.previewState.fileView;

  currentPathLabel = computed(() => {
    const stack = this.folderStack();
    if (stack.length === 0) {
      return 'Start';
    }

    return stack[stack.length - 1].name;
  });

  // Skriver ut pathen i header. Skär av två nivåer upp så att det blir "..>mapp1>mapp2>NUVARANDE MAPP"
  parentPathLabel = computed(() => {
    const stack = this.folderStack();
    const parentNames = stack.slice(0, -1).map((folder) => folder.name);

    // Root visar bara "Start" i currentPathLabel.
    if (stack.length === 0) {
      return '';
    }

    if (parentNames.length <= 2) {
      return ['Start', ...parentNames].join(' > ');
    }

    return ['Start', '..', ...parentNames.slice(-2)].join(' > ');
  });

  async ngOnInit() {
    await this.loadFolderContext(null);
  }

  private async loadFolderContext(folderId: number | null) {
    this.previewState.selectedFolderId.set(folderId);

    if (folderId === null) {
      await Promise.all([
        this.loadRootFolders(),
        this.loadRootFiles(),
      ]);
      return;
    }

    await Promise.all([
      this.loadChildFolders(folderId),
      this.loadFilesForFolder(folderId),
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

  private async loadChildFolders(folderId: number) {
    try {
      const folders = await this.apiService.getFolderChildren(folderId);
      this.previewState.folderView.set(folders.map((folder) => this.mapFolderToCard(folder)));
    } catch (error) {
      console.error('Kunde inte hämta undermappar', error);
      this.previewState.folderView.set([]);
    }
  }

  private async loadRootFiles() {
    try {
      const files = await this.apiService.getAllFiles();
      const mappedFiles = files
        .filter((file) => file.parentId === null)
        .map((file) => this.mapFileToCard(file))
        .sort((a, b) => new Date(b.createdAt ?? 0).getTime() - new Date(a.createdAt ?? 0).getTime());

      this.previewState.fileView.set(mappedFiles);
    } catch (error) {
      console.error('Kunde inte hämta filer', error);
      this.previewState.fileView.set([]);
    }
  }

  private async loadFilesForFolder(folderId: number) {
    try {
      const files = await this.apiService.getFilesByFolder(folderId);
      const mappedFiles = files
        .map((file) => this.mapFileToCard(file))
        .sort((a, b) => new Date(b.createdAt ?? 0).getTime() - new Date(a.createdAt ?? 0).getTime());

      this.previewState.fileView.set(mappedFiles);
    } catch (error) {
      console.error('Kunde inte hämta filer för mappen', error);
      this.previewState.fileView.set([]);
    }
  }

  private mapFolderToCard(folder: Folder): CardItem {
    return {
      id: folder.id,
      parentId: folder.parentId,
      title: folder.name,
      type: 'folder',
    };
  }

  private mapFileToCard(file: ServerFile): CardItem {
    const extension = file.name?.split('.').pop()?.toLowerCase() ?? 'file';

    return {
      id: file.id,
      parentId: file.parentId,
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

  async openFolder(folder: CardItem) {
    if (!folder.id) {
      return;
    }

    this.folderStack.update((current) => [...current, { id: folder.id!, name: folder.title }]);
    await this.loadFolderContext(folder.id);
  }

  async goBackOneLevel() {
    const currentStack = this.folderStack();
    if (currentStack.length === 0) {
      return;
    }

    const nextStack = currentStack.slice(0, -1);
    this.folderStack.set(nextStack);

    const targetFolderId = nextStack.length > 0 ? nextStack[nextStack.length - 1].id : null;
    await this.loadFolderContext(targetFolderId);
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
