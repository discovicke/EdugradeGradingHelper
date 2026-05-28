import { Component, computed, inject, signal } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { Card, CardItem } from '../card/card.component';
import { TextNoteComponent } from '../text-note/text-note.component';
import { Quickaction } from '../quick-action/quick-action.component';
import { TakePhotoComponent } from '../take-photo/take-photo.component';
import { SearchbarComponent } from '../searchbar/searchbar.component';
import { ApiService, Folder, ServerFile } from '../../services/api.service';
import { ActivatedRoute, Router } from '@angular/router';
import { PreviewWindowComponent } from '../preview-window/preview-window.component';

@Component({
  selector: 'app-main-view.component',
  imports: [Card, TextNoteComponent, Quickaction, SearchbarComponent, TakePhotoComponent, PreviewWindowComponent],
  templateUrl: './main-view.component.html',
  styleUrl: './main-view.component.scss',
})
export class MainViewComponent {
  private readonly textExtensions = new Set([
    'txt', 'md', 'json', 'xml', 'csv', 'yml', 'yaml', 'log',
    'html', 'css', 'js', 'ts', 'sql', 'cs', 'sh', 'ps1'
  ]);

  previewState = inject(PreviewStateService);
  apiService = inject(ApiService);
  route = inject(ActivatedRoute);
  router = inject(Router);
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
    this.route.paramMap.subscribe((params) => {
      void this.syncRouteToFolderContext(params.get('folderId'));
    });
  }

  private async syncRouteToFolderContext(folderIdParam: string | null) {
    if (!folderIdParam) {
      this.folderStack.set([]);
      await this.loadFolderContext(null);
      return;
    }

    const folderId = Number(folderIdParam);
    if (!Number.isInteger(folderId) || folderId <= 0) {
      await this.router.navigate(['/']);
      return;
    }

    try {
      const stack = await this.buildFolderStack(folderId);
      this.folderStack.set(stack);
      await this.loadFolderContext(folderId);
    } catch (error) {
      console.error('Kunde inte läsa mapp från URL', error);
      await this.router.navigate(['/']);
    }
  }

  private async buildFolderStack(folderId: number) {
    const stack: Array<{ id: number; name: string }> = [];
    let currentId: number | null = folderId;
    let safetyCounter = 0;

    while (currentId !== null && safetyCounter < 50) {
      const folder = await this.apiService.getFolderById(currentId);
      stack.push({ id: folder.id, name: folder.name });
      currentId = folder.parentId;
      safetyCounter += 1;
    }

    return stack.reverse();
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

    await this.router.navigate(['/folders', folder.id]);
  }

  async goBackOneLevel() {
    const currentStack = this.folderStack();
    if (currentStack.length === 0) {
      return;
    }

    if (currentStack.length === 1) {
      await this.router.navigate(['/']);
      return;
    }

    const parentFolder = currentStack[currentStack.length - 2];
    await this.router.navigate(['/folders', parentFolder.id]);
  }

  openQuickActions() {
    this.isQuickActionOpen.set(true);
  }

  handleDirectoryCreated(name: string) {
    console.log(name);
  }

  // Preview-state
  isPreviewOpen = signal(false);
  isLoadingPreview = signal(false);
  previewError = signal<string | null>(null);
  previewItem = signal<CardItem | null>(null);
  previewUrl = signal<string | null>(null);
  previewText = signal<string | null>(null);

  canPreviewCurrentFile = computed(() => {
    const item = this.previewItem();
    return !!item && item.type === 'file' && item.extension !== 'log';
  });

  async openFile(file: CardItem) {
    if (!file.id || file.extension === 'log') return;

    this.previewItem.set(file);
    this.previewError.set(null);
    this.previewText.set(null);
    this.previewUrl.set(null);
    this.isPreviewOpen.set(true);
    this.isLoadingPreview.set(true);

    try {
      const blob = await this.apiService.getFileContent(file.id);
      const ext = (file.extension ?? '').toLowerCase();
      const blobUrl = URL.createObjectURL(blob);

      // Keep a download URL for all files shown in preview.
      this.previewUrl.set(blobUrl);

      if (this.isTextLikeFile(ext, blob.type)) {
        this.previewText.set(await blob.text());
      }
    } catch (e) {
      this.previewError.set('Kunde inte läsa filen för förhandsvisning.');
    } finally {
      this.isLoadingPreview.set(false);
    }
  }

  private isTextLikeFile(extension: string, mimeType: string) {
    return this.textExtensions.has(extension) || mimeType.startsWith('text/');
  }

  closePreview() {
    const url = this.previewUrl();
    if (url) URL.revokeObjectURL(url);

    this.isPreviewOpen.set(false);
    this.previewItem.set(null);
    this.previewUrl.set(null);
    this.previewText.set(null);
    this.previewError.set(null);
  }

  downloadPreviewFile() {
    const item = this.previewItem();
    const url = this.previewUrl();
    if (!item || !url) return;

    const a = document.createElement('a');
    a.href = url;
    a.download = item.title;
    a.click();
  }
}
