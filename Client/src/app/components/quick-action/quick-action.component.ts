import { Component, inject, input, output } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Folder } from '../../services/api.service';
import { CardItem } from '../card/card.component';
import { PreviewStateService } from '../../services/preview-state.service';

export type activeMenuView =
  | 'quickActionOverview'
  | 'createDirectoryView'
  | 'editDirectoryView'
  | 'deleteDirectoryView'
  | 'deletedInfoView'

export type activeMenuAction =
  | 'showOverview'
  | 'showCreateView'
  | 'showEditView'
  | 'showDeleteView'
  | 'showDeletedInfoView'


const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showCreateView: 'createDirectoryView',
  showEditView: 'editDirectoryView',
  showDeleteView: 'deleteDirectoryView',
  showDeletedInfoView: 'deletedInfoView',
};

@Component({
  selector: 'app-quickaction',
  imports: [],
  templateUrl: './quick-action.component.html',
  styleUrl: './quick-action.component.scss',
})
export class Quickaction {
  apiService = inject(ApiService);
  stateService = inject(PreviewStateService);

  currentFolder: Folder | null = null;
  createErrorMessage = '';

  isOpen = input.required<boolean>();
  readonly close = output<void>();
  currentState: activeMenuView = 'quickActionOverview';

  setState(action: activeMenuAction) {
    this.currentState = actionToState[action];
  }

  protected async createFolderFromInput(dirName: string) {
    const trimmedName = dirName.trim();
    if (!trimmedName) {
      return;
    }

    this.createErrorMessage = '';

    try {
      this.currentFolder = await this.apiService.createFolder(trimmedName);

      const currentFolderCard: CardItem = {
        title: this.currentFolder.name,
        type: 'folder'
      };

      this.stateService.addFolderCard(currentFolderCard);
      this.setState('showOverview');
    } catch (error) {
      console.error('Kunde inte skapa mappen', error);
      this.createErrorMessage = 'Kunde inte skapa mappen. Försök igen.';
    }
  }

  closeMenu() {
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
}
