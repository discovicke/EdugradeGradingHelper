import { Component, inject, input, output, WritableSignal } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Folder } from '../../services/api.service';

export type activeMenuView =
  | 'quickActionOverview'
  | 'createDirectoryView'
  | 'editDirectoryView'
  | 'deleteDirectoryView'
  | 'takePhotoView';

export type activeMenuAction =
  | 'showOverview'
  | 'showCreateView'
  | 'showEditView'
  | 'showDeleteView'
  | 'showTakePhotoView';

const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showCreateView: 'createDirectoryView',
  showEditView: 'editDirectoryView',
  showDeleteView: 'deleteDirectoryView',
  showTakePhotoView: 'takePhotoView',
};

@Component({
  selector: 'app-quickaction',
  imports: [],
  templateUrl: './quick-action.component.html',
  styleUrl: './quick-action.component.scss',
})
export class Quickaction {
  apiService = inject(ApiService);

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

    console.log(`Den här mappen har skapats: ${this.currentFolder.name}`);

    /*this.directoryCreated.emit(dirName);*/
    this.setState('showOverview');
  }

  closeMenu() {
    this.isOpen().set(false);
  }

  onFileSelected(event: any) {
    console.log('Nu har vi valt en fil', event);
  }





}
