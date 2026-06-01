import { Component, inject, input, output } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';
import { TextNoteComponent } from '../text-note/text-note.component';

export type activeMenuView =
  | 'quickActionOverview'
  | 'editDirectoryView'
  | 'deleteDirectoryView'
  | 'deletedInfoView'
  | 'noteView'

export type activeMenuAction =
  | 'showOverview'
  | 'showEditView'
  | 'showDeleteView'
  | 'showDeletedInfoView'
  | 'showNoteView'


const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showEditView: 'editDirectoryView',
  showDeleteView: 'deleteDirectoryView',
  showDeletedInfoView: 'deletedInfoView',
  showNoteView: 'noteView',
};

@Component({
  selector: 'app-quickaction',
  imports: [TextNoteComponent],
  templateUrl: './quick-action.component.html',
  styleUrl: './quick-action.component.scss',
})
export class Quickaction {
  stateService = inject(PreviewStateService);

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
