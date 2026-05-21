import { Component, inject, input, output, WritableSignal } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Folder } from '../../services/api.service';
import { CardItem } from '../card/card.component';
import {PreviewStateService} from '../../services/preview-state.service';

export type activeMenuView =
  | 'quickActionOverview'
  | 'createDirectoryView'
  | 'editDirectoryView'
  | 'deleteDirectoryView'
  | 'takePhotoView'
  | 'deletedInfoView'

export type activeMenuAction =
  | 'showOverview'
  | 'showCreateView'
  | 'showEditView'
  | 'showDeleteView'
  | 'showTakePhotoView'
  | 'showDeletedInfoView'


const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showCreateView: 'createDirectoryView',
  showEditView: 'editDirectoryView',
  showDeleteView: 'deleteDirectoryView',
  showTakePhotoView: 'takePhotoView',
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
  stateService= inject(PreviewStateService);

  currentFolder: Folder | null = null;

  isOpen = input.required<WritableSignal<boolean>>();

  currentState: activeMenuView = 'quickActionOverview';
  readonly directoryCreated = output<string>();

  setState(action: activeMenuAction) {
    this.currentState = actionToState[action];
  }

  protected async onCreateSubmit(dirName: string) {
    if (!dirName) {
      return;
    }

    this.currentFolder = await this.apiService.createFolder(dirName);

    const currentFolderCard: CardItem = {
      title: this.currentFolder.name,
      type: 'folder'
    };

    this.stateService.folderView.update(current => [
      ...current,
      currentFolderCard
    ]);

    /*this.directoryCreated.emit(dirName);*/
    this.setState('showOverview');
  }

  closeMenu() {
    this.isOpen().set(false);
  }

  onFileSelected(event: any) {
    console.log('Nu har vi valt en fil', event);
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
