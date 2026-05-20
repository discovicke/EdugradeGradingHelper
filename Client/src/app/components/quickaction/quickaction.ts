import {Component, input, output, WritableSignal} from '@angular/core';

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
  templateUrl: './quickaction.html',
  styleUrl: './quickaction.scss',
})
export class Quickaction {
  isOpen = input.required<WritableSignal<boolean>>();

  currentState: activeMenuView = 'quickActionOverview';
  readonly directoryCreated = output<string>();

  setState(action: activeMenuAction) {
    this.currentState = actionToState[action];
  }

  protected onCreateSubmit(dirName: string) {
    if (!dirName) return;
    this.directoryCreated.emit(dirName);
    this.setState('showOverview');
    }

  closeMenu() {
    this.isOpen().set(false);
  }

  onFileSelected(event: any) {
    console.log('Nu har vi valt en fil', event);
  }

  

}
