import { Component, inject, input, output } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Folder } from '../../services/api.service';
import { CardItem } from '../card/card.component';
import { PreviewStateService } from '../../services/preview-state.service';
import { TextNoteComponent } from '../text-note/text-note.component';
import {AddChecklistToFolderComponent} from '../checklist/add-checklist-to-folder/add-checklist-to-folder.component';

export type activeMenuView =
  | 'quickActionOverview'
  | 'createDirectoryView'
  | 'editDirectoryView'
  | 'deleteDirectoryView'
  | 'uploadFileView'
  | 'deletedInfoView'
  | 'noteView'
  | 'checklistView'

export type activeMenuAction =
  | 'showOverview'
  | 'showCreateView'
  | 'showEditView'
  | 'showDeleteView'
  | 'showUploadFileView'
  | 'showDeletedInfoView'
  | 'showNoteView'
  | 'checklistView'


const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showCreateView: 'createDirectoryView',
  showEditView: 'editDirectoryView',
  showDeleteView: 'deleteDirectoryView',
  showUploadFileView: 'uploadFileView',
  showDeletedInfoView: 'deletedInfoView',
  showNoteView: 'noteView',
  checklistView: 'checklistView',
};

@Component({
  selector: 'app-quickaction',
  imports: [TextNoteComponent, AddChecklistToFolderComponent],
  templateUrl: './quick-action.component.html',
  styleUrl: './quick-action.component.scss',
})
export class Quickaction {
  apiService = inject(ApiService);
  stateService = inject(PreviewStateService);

  currentFolder: Folder | null = null;
  createErrorMessage = '';
  uploadErrorMessage = '';
  uploadSuccessMessage = '';
  isUploading = false;

  isOpen = input.required<boolean>();
  forceOverview = input(false);
  readonly close = output<void>();
  currentState: activeMenuView = 'quickActionOverview';

  setState(action: activeMenuAction) {
    this.currentState = actionToState[action];
  }

  isDesktopExpanded() {
    return this.forceOverview() && this.currentState !== 'quickActionOverview';
  }

  protected async createFolderFromInput(dirName: string) {
    const trimmedName = dirName.trim();
    if (!trimmedName) {
      return;
    }

    this.createErrorMessage = '';

    try {
      this.currentFolder = await this.apiService.createFolder(trimmedName, this.stateService.selectedFolderId());

      const currentFolderCard: CardItem = {
        id: this.currentFolder.id,
        parentId: this.currentFolder.parentId,
        title: this.currentFolder.name,
        type: 'folder'
      };

      this.stateService.addFolderCard(currentFolderCard);
      this.closeMenu();
    } catch (error) {
      console.error('Kunde inte skapa mappen', error);
      this.createErrorMessage = 'Kunde inte skapa mappen. Försök igen.';
    }
  }

  closeMenu() {
    if (this.forceOverview() && this.currentState !== 'quickActionOverview') {
      this.currentState = 'quickActionOverview';
      return;
    }

    if (this.forceOverview()) {
      return;
    }

    this.close.emit();
  }

  onEditSubmit(dirName: string) {
    if (!dirName) {
      return;
    }

    console.log('Nu har vi ändrat filens namn till', dirName);
  }

  onDeleteSubmit() {

    //TODO: Kolla vilken mapp vi befinner oss i - via state (när mappstrukturen funkar)
    //TODO: Skicka anrop till apiService för att ta bort aktuell mapp.

    console.log('Nu har du raderat mappen!');

    this.setState('showDeletedInfoView');
  }

  async onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const selectedFile = input.files?.[0];

    if (!selectedFile) {
      return;
    }

    this.uploadErrorMessage = '';
    this.uploadSuccessMessage = '';
    this.isUploading = true;

    try {
      const uploadResult = await this.apiService.uploadFile(selectedFile, this.stateService.selectedFolderId());

      const extension = selectedFile.name.split('.').pop()?.toLowerCase() ?? 'file';
      this.stateService.prependFileCard({
        title: selectedFile.name,
        type: 'file',
        extension,
        createdAt: uploadResult.createdAt,
      });

      this.uploadSuccessMessage = 'Uppladdning klar! Filen finns nu i tidslinjen.';
      this.closeMenu();
    } catch (error) {
      console.error('Kunde inte ladda upp filen', error);
      this.uploadErrorMessage = 'Kunde inte ladda upp filen. Försök igen.';
    } finally {
      this.isUploading = false;
      input.value = '';
    }
  }
}
