import {Component} from '@angular/core';

export type activeMenuView =
  | 'quickActionOverview'
  | 'createDirectory'
  | 'editDirectory'
  | 'deleteDirectory';

export type activeMenuAction =
  | 'showOverview'
  | 'showCreate'
  | 'showEdit'
  | 'showDelete';

const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showCreate: 'createDirectory',
  showEdit: 'editDirectory',
  showDelete: 'deleteDirectory',
};

@Component({
  selector: 'app-quickaction',
  imports: [ ],
  templateUrl: './quickaction.html',
  styleUrl: './quickaction.scss',
})

export class Quickaction {
  isOpen = true;
  directoryName = '';

  currentState: activeMenuView = 'quickActionOverview';

  setState(action: activeMenuAction) {
    this.currentState = actionToState[action];
  }

  closeMenu() {
    this.isOpen = false;
  }

  onSubmit() {
    // TODO: hook these actions to API/service calls.
    this.directoryName = '';
    this.setState ('showOverview');
  }
}
