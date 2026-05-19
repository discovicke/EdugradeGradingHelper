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
  imports: [],
  templateUrl: './quickaction.html',
  styleUrl: './quickaction.scss',
})

export class Quickaction {

  currentState: activeMenuView = 'quickActionOverview';

  setState(action: activeMenuAction) {
    this.currentState = actionToState[action];
  }


  protected onSubmit() {

  }
}
