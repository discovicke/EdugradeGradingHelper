import { Component, computed, inject, signal } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { Card, CardItem } from '../card/card.component';
import { TextNoteComponent } from '../text-note/text-note.component';
import { Quickaction } from '../quick-action/quick-action.component';
import { TakePhotoComponent } from '../take-photo/take-photo.component';
import { SearchbarComponent } from '../searchbar/searchbar.component';
import { ApiService, Folder, ServerFile } from '../../services/api.service';
import { ActivatedRoute, Router } from '@angular/router';
import {AddChecklistToFolderComponent} from '../checklist/add-checklist-to-folder/add-checklist-to-folder.component';
import {ChecklistInstanceService} from '../../services/checklist-instance.service';
import {ChecklistInstance} from '../../models/checklist-instance-models';
import { FolderStateService } from '../../services/folder-state.service';

@Component({
  selector: 'app-main-view.component',
  imports: [Card, TextNoteComponent, Quickaction, SearchbarComponent, TakePhotoComponent, AddChecklistToFolderComponent],
  templateUrl: './main-view.component.html',
  styleUrl: './main-view.component.scss',
})
export class MainViewComponent {

  previewState = inject(PreviewStateService);
  apiService = inject(ApiService);
  route = inject(ActivatedRoute);
  router = inject(Router);
  checklistInstanceService = inject(ChecklistInstanceService);
  folderState = inject(FolderStateService);

  isQuickActionOpen = signal(false);
  folderStack = signal<Array<{ id: number; name: string }>>([]);
  canGoBack = computed(() => this.folderStack().length > 0);

  foldersShown = this.previewState.showFolder;
  folderView = this.previewState.folderView;
  fileView = this.previewState.fileView;
  checklists = this.checklistInstanceService.checklistInstances;
  checklistView = computed(() =>
    this.checklists().map(checklist =>
      this.mapChecklistInstanceToCard(checklist)
    )
  );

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
    this.folderState.changeFolder(folderId);

    if (folderId === null) {
      this.checklistInstanceService.checklistInstances.set([]);
      await Promise.all([
        this.loadRootFolders(),
        this.loadRootFiles(),
      ]);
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
      await this.checklistInstanceService.getChecklistInstances();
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

  openFile(fileTitle: string) {
    console.log(`Filen ${fileTitle} är öppnad`);
  }

  openQuickActions() {
    this.isQuickActionOpen.set(true);
  }

  handleDirectoryCreated(name: string) {
    console.log(name);
  }

  private mapChecklistInstanceToCard(checklistInstance: ChecklistInstance): CardItem {
    return {
      id: checklistInstance.id, //kan senare användas för att hitta kopplad ChecklistInstance
      title: checklistInstance.name,
      type: 'checklist',
    };
  }

  async openChecklistInstance(id?: number) {
    if (!id) return;

    const checklistInstance = this.checklists()
      .find(cli => cli.id === id);

    if (!checklistInstance) return;

    this.checklistInstanceService.currentChecklistInstance.set(checklistInstance);

    await this.router.navigate(['/checklist-view', id]);
  }
}
