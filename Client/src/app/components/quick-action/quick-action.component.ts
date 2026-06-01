import { Component, input, output } from '@angular/core';
import { TextNoteComponent } from '../text-note/text-note.component';
import {AddChecklistToFolderComponent} from '../checklist/add-checklist-to-folder/add-checklist-to-folder.component';

export type activeMenuView =
  | 'quickActionOverview'
  | 'noteView'
  | 'checklistView'

export type activeMenuAction =
  | 'showOverview'
  | 'showNoteView'
  | 'checklistView'


const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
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

}
