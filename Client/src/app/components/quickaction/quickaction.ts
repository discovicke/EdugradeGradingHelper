import { Component, output } from '@angular/core';

export type activeMenuView =
  | 'quickActionOverview'
  | 'createDirectoryView'
  | 'editDirectoryView'
  | 'deleteDirectoryView';

export type activeMenuAction =
  | 'showOverview'
  | 'showCreateView'
  | 'showEditView'
  | 'showDeleteView';

const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showCreateView: 'createDirectoryView',
  showEditView: 'editDirectoryView',
  showDeleteView: 'deleteDirectoryView',
};

@Component({
  selector: 'app-quickaction',
  imports: [],
  templateUrl: './quickaction.html',
  styleUrl: './quickaction.scss',
})
export class Quickaction {
  currentState: activeMenuView = 'quickActionOverview';
  readonly directoryCreated = output<string>();

  setState(action: activeMenuAction) {
    this.currentState = actionToState[action];
  }

  protected handleCreateSubmit(dirName: string) {
    if (!dirName) return;
    this.directoryCreated.emit(dirName);
  }
}
