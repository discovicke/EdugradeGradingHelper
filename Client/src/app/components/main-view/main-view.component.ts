import { Component, computed, inject, signal, DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { debounceTime } from 'rxjs/operators';
import { PreviewStateService } from '../../services/preview-state.service';
import { Card, CardItem } from '../card/card.component';
import { TextNoteComponent } from '../text-note/text-note.component';
import { Quickaction } from '../quick-action/quick-action.component';
import { TakePhotoComponent } from '../take-photo/take-photo.component';
import { SearchbarComponent } from '../searchbar/searchbar.component';
import { ApiService, Folder, ServerFile } from '../../services/api.service';
import { ActivatedRoute, Router } from '@angular/router';
import { AddChecklistToFolderComponent } from '../checklist/add-checklist-to-folder/add-checklist-to-folder.component';
import { ModifyChecklistComponent } from '../checklist/modify-checklist/modify-checklist.component';
import { ChecklistViewComponent } from '../checklist/checklist-view/checklist-view.component';
import { ChecklistInstanceService } from '../../services/checklist-instance.service';

function parseUtcDate(value: Date | string | undefined | null): Date {
  if (!value) return new Date(0);
  if (typeof value === 'string') {
    const hasTz = /[Zz]$/.test(value) || /[+-]\d{2}:\d{2}$/.test(value);
    return new Date(hasTz ? value : value + 'Z');
  }
  return new Date(value);
}
import { ChecklistService } from '../../services/checklist.service';
import { ChecklistInstance } from '../../models/checklist-instance-models';
import { FolderStateService } from '../../services/folder-state.service';
import { ToastService } from '../../services/toast.service';
import { HeaderSiblingFolder, MainHeaderComponent } from '../main-header/main-header.component';
import { SummaryComponent } from '../summary/summary.component';
import { AddCardComponent } from '../add-card/add-card.component';
import { PreviewWindowComponent } from '../preview-window/preview-window.component';
import { DeleteButtonComponent } from '../checklist/delete-button/delete-button.component';
import fuzzysort from 'fuzzysort';
import heic2any from 'heic2any';
import { LucideX } from '@lucide/angular';
import { ConflictEnum } from '../../models/conflict-enum.models';
import { FileConflictModalComponent } from './file-conflict-modal/file-conflict-modal.component';
import { UploadQueueService } from '../../services/upload-queue.service';

@Component({
  selector: 'app-main-view.component',
  imports: [
    Card,
    TextNoteComponent,
    Quickaction,
    SearchbarComponent,
    TakePhotoComponent,
    MainHeaderComponent,
    PreviewWindowComponent,
    AddChecklistToFolderComponent,
    AddCardComponent,
    ModifyChecklistComponent,
    DeleteButtonComponent,
    SummaryComponent,
    ModifyChecklistComponent,
    ChecklistViewComponent,
    FileConflictModalComponent,
    LucideX
  ],
  templateUrl: './main-view.component.html',
  styleUrl: './main-view.component.scss',
})
export class MainViewComponent {
  private readonly textExtensions = new Set([
    'txt',
    'md',
    'json',
    'xml',
    'csv',
    'yml',
    'yaml',
    'log',
    'html',
    'css',
    'js',
    'ts',
    'sql',
    'cs',
    'sh',
    'ps1',
  ]);

  previewState = inject(PreviewStateService);
  apiService = inject(ApiService);
  route = inject(ActivatedRoute);
  router = inject(Router);
  checklistInstanceService = inject(ChecklistInstanceService);
  checklistService = inject(ChecklistService);
  folderState = inject(FolderStateService);
  toastService = inject(ToastService);
  uploadQueueService = inject(UploadQueueService);
  private destroyRef = inject(DestroyRef);

  private searchScopeLoaded = false;
  private searchScopeFolders: Folder[] = [];
  private searchScopeFiles: ServerFile[] = [];

  isQuickActionOpen = signal(false);
  isDesktopLayout = signal(
    typeof window !== 'undefined' && window.matchMedia('(min-width: 1100px)').matches,
  );
  quickActionVisible = computed(() => !this.isDesktopLayout() && this.isQuickActionOpen());
  folderStack = signal<Array<{ id: number; name: string }>>([]);
  siblingFolders = signal<HeaderSiblingFolder[]>([]);
  canGoBack = computed(() => this.folderStack().length > 0);
  canDownloadArchive = computed(() => true);
  isDownloadingFolderArchive = signal(false);
  folderArchiveProgress = signal<number | null>(null);

  summaryRefreshTrigger = signal(0);
  isContentVisible = signal(false); // Ny signal för att styra synligheten av innehållet

  foldersShown = this.previewState.showFolder;
  folderView = this.previewState.folderView;
  fileView = this.previewState.fileView;
  checklists = this.checklistInstanceService.checklistInstances;
  checklistView = computed(() =>
    this.checklists().map((checklist) => this.mapChecklistInstanceToCard(checklist)),
  );

  currentPathLabel = computed(() => {
    const stack = this.folderStack();
    if (stack.length === 0) {
      return 'Start';
    }

    return stack[stack.length - 1].name;
  });

  // Visar parent path i headern. Start renderas i header-komponenten.
  parentPathLabel = computed(() => {
    const stack = this.folderStack();
    if (stack.length < 2) {
      return '';
    }

    // Visa bara den senaste föräldern, djupare nivåer representeras av "> .. >"
    // Show only the direct parent name; deeper levels are represented by a single ellipsis marker.
    return stack[stack.length - 2].name;
  });

  showCollapsedPathMarker = computed(() => this.folderStack().length > 2);

  async ngOnInit() {
    if (typeof window !== 'undefined') {
      const mediaQuery = window.matchMedia('(min-width: 1100px)');
      this.isDesktopLayout.set(mediaQuery.matches);
      mediaQuery.addEventListener('change', (event) => {
        this.isDesktopLayout.set(event.matches);
      });
    }

    this.uploadQueueService.uploadCompleted.pipe(
      debounceTime(500),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(() => {
      const currentFolderId = this.previewState.selectedFolderId();
      this.loadFolderContext(currentFolderId);
    });

    this.uploadQueueService.checklistCompleted.pipe(
      debounceTime(500),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(() => {
      const currentFolderId = this.previewState.selectedFolderId();
      this.loadFolderContext(currentFolderId);
    });

    this.route.paramMap.subscribe((params) => {
      void this.syncRouteToFolderContext(params.get('folderId'));
    });
  }

  private async syncRouteToFolderContext(folderIdParam: string | null) {
    if (!folderIdParam) {
      this.folderStack.set([]);
      await this.loadFolderContext(null);
      await this.loadRootDropdownFolders();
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
      await this.loadSiblingFolders(folderId);
    } catch (error) {
      console.error('Kunde inte läsa mapp från URL', error);
      await this.router.navigate(['/']);
    }
  }

  private async loadSiblingFolders(currentFolderId: number) {
    try {
      const siblings = await this.apiService.getSiblingFolders(currentFolderId);

      this.siblingFolders.set(siblings.map((folder) => ({id: folder.id, name: folder.name})));
    } catch (error) {
      console.error('Kunde inte hämta syskonmappar', error);
      this.siblingFolders.set([]);
    }
  }

  private async loadRootDropdownFolders() {
    try {
      const roots = await this.apiService.getRootFolders();
      this.siblingFolders.set(roots.map((folder) => ({id: folder.id, name: folder.name})));
    } catch (error) {
      console.error('Kunde inte hämta root-mappar till dropdown', error);
      this.siblingFolders.set([]);
    }
  }

  private async buildFolderStack(folderId: number) {
    const stack: Array<{ id: number; name: string }> = [];
    let currentId: number | null = folderId;
    let safetyCounter = 0;

    while (currentId !== null && safetyCounter < 50) {
      const folder = await this.apiService.getFolderById(currentId);
      stack.push({id: folder.id, name: folder.name});
      currentId = folder.parentId;
      safetyCounter += 1;
    }

    return stack.reverse();
  }

  private async loadFolderContext(folderId: number | null) {

    this.searchScopeLoaded = false;
    this.searchScopeFolders = [];
    this.searchScopeFiles = [];

    this.previewState.selectedFolderId.set(folderId);
    this.folderState.changeFolder(folderId);

    if (folderId === null) {
      this.checklistInstanceService.checklistInstances.set([]);
      await Promise.all([this.loadRootFolders(), this.loadRootFiles()]);
      return;
    }

    await Promise.all([
      this.loadChildFolders(folderId),
      this.loadFilesForFolder(folderId),
      this.loadChecklistInstances(),
    ]);
  }

  private async loadChecklistInstances() {
    try {
      const folderId = this.folderState.currentFolderId();
      if (!folderId) return;
      await this.checklistInstanceService.getChecklistInstances(folderId);
    } catch (error) {
      console.error('Kunde inte hämta checklist-instanser', error);
      this.checklistInstanceService.checklistInstances.set([]);
    }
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
        .sort(
          (a, b) => parseUtcDate(b.createdAt).getTime() - parseUtcDate(a.createdAt).getTime(),
        );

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
        .sort(
          (a, b) => parseUtcDate(b.createdAt).getTime() - parseUtcDate(a.createdAt).getTime(),
        );

      this.previewState.fileView.set(mappedFiles);
    } catch (error) {
      console.error('Kunde inte hämta filer för mappen', error);
      this.previewState.fileView.set([]);
    }
  }

  private mapFolderToCard(folder: Folder): CardItem {
    const childFolderNames = (folder.children ?? []).map((child) => child.name).filter(Boolean);

    return {
      id: folder.id,
      parentId: folder.parentId,
      title: folder.name,
      description: childFolderNames.join(' • '),
      type: 'folder',
      isCompleted: folder.isCompleted,
      completedChecklistCount: folder.completedChecklistCount,
      totalChecklistCount: folder.totalChecklistCount,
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

  async navigateToRootFromHeader() {
    await this.router.navigate(['/']);
  }

  async navigateToSiblingFolder(folderId: number) {
    await this.router.navigate(['/folders', folderId]);
  }

  async downloadCurrentFolderArchive() {
    const folderId = this.previewState.selectedFolderId();
    if (this.isDownloadingFolderArchive()) {
      return;
    }

    this.isDownloadingFolderArchive.set(true);
    this.folderArchiveProgress.set(0);

    try {
      const response =
        folderId === null
          ? await this.apiService.downloadRootArchive((progress) => {
            this.folderArchiveProgress.set(progress);
          })
          : await this.apiService.downloadFolderArchive(folderId, (progress) => {
            this.folderArchiveProgress.set(progress);
          });

      const archiveBlob = response.body;
      if (!archiveBlob) {
        console.error('Kunde inte läsa zip-innehåll från servern.');
        return;
      }

      const fileName = this.parseArchiveFileName(response.headers.get('content-disposition'));
      const fallbackName = folderId === null ? 'root.zip' : `${this.currentPathLabel() || 'folder'}.zip`;
      const downloadName = fileName ?? fallbackName;

      const blobUrl = URL.createObjectURL(archiveBlob);
      const anchor = document.createElement('a');
      anchor.href = blobUrl;
      anchor.download = downloadName;
      anchor.click();
      URL.revokeObjectURL(blobUrl);
    } catch (error) {
      console.error('Kunde inte ladda ner mappen som zip', error);
    } finally {
      this.folderArchiveProgress.set(null);
      this.isDownloadingFolderArchive.set(false);
    }
  }

  openQuickActions() {
    if (this.isDesktopLayout()) {
      return;
    }

    this.isQuickActionOpen.set(true);
  }

  closeQuickActions() {
    if (this.isDesktopLayout()) {
      return;
    }

    this.isQuickActionOpen.set(false);
  }

  handleDirectoryCreated(name: string) {
    console.log(name);
  }

  private mapChecklistInstanceToCard(checklistInstance: ChecklistInstance): CardItem {
    return {
      id: checklistInstance.id, //kan senare användas för att hitta kopplad ChecklistInstance
      title: checklistInstance.name,
      type: 'checklist',
      checklistInstance,
    };
  }

  async openChecklistInstance(id?: number) {
    if (!id) return;

    this.checklistViewInstanceId.set(id);
    this.isChecklistViewOpen.set(true);
  }

  closeChecklistView() {
    this.isChecklistViewOpen.set(false);
    this.checklistViewInstanceId.set(null);
  }

  onChecklistUpdated() {
    this.summaryRefreshTrigger.update(n => n + 1);
    const currentFolderId = this.previewState.selectedFolderId();
    if (currentFolderId !== null) {
      this.loadChecklistInstances();
    }
  }

  isChecklistViewOpen = signal(false);
  checklistViewInstanceId = signal<number | null>(null);

  isCreateTemplateOpen = signal(false);
  addChecklistModalOpenRequest = signal(0);

  openCreateTemplateModal() {
    this.isCreateTemplateOpen.set(true);
  }

  closeCreateTemplateModal() {
    this.isCreateTemplateOpen.set(false);
  }

  async handleTemplateSaved() {
    await this.checklistService.getChecklists();
    this.addChecklistModalOpenRequest.update(n => n + 1);
    this.isCreateTemplateOpen.set(false);
  }

  isCreateFolderDialogOpen = signal(false);
  newFolderName = signal('');

  isConflictModalOpen = signal(false);
  conflictFileName = signal('');
  pendingFile = signal<File | null>(null);
  existingFileId = signal<number | null>(null);
  private pendingConflictFiles: { file: File; existingFileId: number }[] = [];

  openCreateFolderDialog() {
    this.newFolderName.set('');
    this.isCreateFolderDialogOpen.set(true);
  }

  closeCreateFolderDialog() {
    this.isCreateFolderDialogOpen.set(false);
    this.newFolderName.set('');
  }

  async submitCreateFolder() {
    const trimmedName = this.newFolderName().trim();
    if (!trimmedName) {
      this.toastService.error('Du behöver ange ett mappnamn.');
      return;
    }

    try {
      const createdFolder = await this.apiService.createFolder(trimmedName, this.previewState.selectedFolderId());
      this.previewState.addFolderCard(this.mapFolderToCard(createdFolder));
      this.closeCreateFolderDialog();
    } catch (error) {
      console.error('Kunde inte skapa mappen', error);
      this.toastService.error('Kunde inte skapa mappen.');
    }
  }

  openFilePicker(fileInput: HTMLInputElement) {
    fileInput.click();
  }

  async onFileSelected(event: Event) {
    console.log('onFileSelected called', event);
    const input = event.target as HTMLInputElement;
    const rawFiles = input.files;

    if (!rawFiles || rawFiles.length === 0) return;

    console.log('files selected:', rawFiles.length);

    const fileArray = Array.from(rawFiles);
    input.value = '';

    const folderId = this.previewState.selectedFolderId();

    const conflicts: { file: File; existingFileId: number }[] = [];

    try {
      for (const file of fileArray) {
        const existing = this.fileView().find(f => f.title === file.name);
        if (existing && existing.id) {
          conflicts.push({ file, existingFileId: existing.id });
        } else {
          this.uploadQueueService.enqueueFile(file, folderId);
        }
      }
    } catch (error) {
      console.error('onFileSelected error', error);
      this.toastService.error('Kunde inte bearbeta filen.');
    }

    if (conflicts.length > 0) {
      this.pendingConflictFiles = conflicts;
      this.showNextConflict();
    }
  }

  private showNextConflict() {
    const next = this.pendingConflictFiles.shift();
    if (!next) return;

    this.pendingFile.set(next.file);
    this.conflictFileName.set(next.file.name);
    this.existingFileId.set(next.existingFileId);
    this.isConflictModalOpen.set(true);
  }

  async handleConflictResolve(resolution: { action: ConflictEnum; newName?: string }) {
    this.isConflictModalOpen.set(false);
    const file = this.pendingFile();
    const existingId = this.existingFileId();

    if (!file || !existingId) {
      this.showNextConflict();
      return;
    }

    const folderId = this.previewState.selectedFolderId();

    if (resolution.action === ConflictEnum.ManualRename && resolution.newName) {
      const renamedFile = new File([file], resolution.newName, { type: file.type });
      this.uploadQueueService.enqueueFile(renamedFile, folderId);
    } else if (resolution.action === ConflictEnum.AutoRename) {
      const autoName = this.generateAutoName(file.name);
      const renamedFile = new File([file], autoName, { type: file.type });
      this.uploadQueueService.enqueueFile(renamedFile, folderId);
    } else if (resolution.action === ConflictEnum.Overwrite) {
      this.uploadQueueService.enqueueFile(file, folderId, ConflictEnum.Overwrite, existingId);
    }

    this.pendingFile.set(null);
    this.existingFileId.set(null);
    this.showNextConflict();
  }

  handleConflictCancel() {
    this.isConflictModalOpen.set(false);
    this.pendingFile.set(null);
    this.existingFileId.set(null);
    this.pendingConflictFiles = [];
  }

  generateAutoName(originalName: string): string {
    const lastDotIndex = originalName.lastIndexOf('.');
    if (lastDotIndex === -1) {
      let counter = 1;
      let newName = `${originalName} (${counter})`;
      while (this.fileView().some((f) => f.title === newName)) {
        counter++;
        newName = `${originalName} (${counter})`;
      }
      return newName;
    }

    const baseName = originalName.substring(0, lastDotIndex);
    const ext = originalName.substring(lastDotIndex);

    let counter = 1;
    let newName = `${baseName} (${counter})${ext}`;

    while (this.fileView().some((f) => f.title === newName)) {
      counter++;
      newName = `${baseName} (${counter})${ext}`;
    }

    return newName;
  }




  async onSearch(query: string) {
    const currentFolderId = this.previewState.selectedFolderId();

    // Om sökfältet töms, ladda normala vyn
    if (!query) {
      await this.loadFolderContext(currentFolderId);
      return;
    }

    // Ladda sök-scopet (alla undermappar och filer) EN gång per mapp
    if (!this.searchScopeLoaded) {
      const [folders, files] = await Promise.all([
        this.apiService.getSearchScopeFolders(currentFolderId),
        this.apiService.getSearchScopeFiles(currentFolderId)
      ]);
      this.searchScopeFolders = folders;
      this.searchScopeFiles = files;
      this.searchScopeLoaded = true;
    }

    // Använd Fuzzysort för att hitta mappar
    const folderResults = fuzzysort.go(query, this.searchScopeFolders, { key: 'name' });
    const matchedFolders = folderResults.map(result => result.obj);

    // Använd Fuzzysort för att hitta filer
    const fileResults = fuzzysort.go(query, this.searchScopeFiles, { key: 'name' });
    const matchedFiles = fileResults.map(result => result.obj);

  // Skriv över vy-statet så att GUI uppdateras direkt
  this.previewState.folderView.set(matchedFolders.map(f => this.mapFolderToCard(f)));
  this.previewState.fileView.set(matchedFiles.map(f => this.mapFileToCard(f)));
}
// Preview-state
isPreviewOpen = signal(false);
isLoadingPreview = signal(false);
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
  this.previewText.set(null);
  this.previewUrl.set(null);
  this.isPreviewOpen.set(true);
  this.isLoadingPreview.set(true);

    try {
      let blob = await this.apiService.getFileContent(file.id);
      const ext = (file.extension ?? '').toLowerCase();

      // HEIC-Konvertering
      if (ext === 'heic') {
        try {
          const convertedBlob = await heic2any({
            blob,
            toType: 'image/jpeg',
            quality: 0.8 // 80% kvalitet för snabbare laddning
          });

        // heic2any kan returnera en array av blobs
        blob = Array.isArray(convertedBlob) ? convertedBlob[0] : convertedBlob;
      } catch (conversionError) {
        console.error('Kunde inte konvertera HEIC:', conversionError);
        this.toastService.error('Ett fel uppstod vid inläsning av bilden.');
        return;
      }
    }

      const blobUrl = URL.createObjectURL(blob);

      // Spara URL:en så att preview-window kan visa den och ladda ner den.
      this.previewUrl.set(blobUrl);

    if (this.isTextLikeFile(ext, blob.type)) {
      this.previewText.set(await blob.text());
    }
  } catch (e) {
    this.toastService.error('Kunde inte läsa filen för förhandsvisning.');
  } finally {
    this.isLoadingPreview.set(false);
  }
}

  private parseArchiveFileName(contentDispositionHeader: string | null) {
    if (!contentDispositionHeader) {
      return null;
    }

    const encodedMatch = contentDispositionHeader.match(/filename\*=UTF-8''([^;]+)/i);
    if (encodedMatch?.[1]) {
      return decodeURIComponent(encodedMatch[1]).trim();
    }

    const plainMatch = contentDispositionHeader.match(/filename="?([^";]+)"?/i);
    return plainMatch?.[1]?.trim() ?? null;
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
