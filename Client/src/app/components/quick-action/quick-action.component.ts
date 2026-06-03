import { Component, input, output } from '@angular/core';
import { TextNoteComponent } from '../text-note/text-note.component';
import { LucideArrowLeft, LucideSquarePen, LucideX } from '@lucide/angular';

export type activeMenuView =
  | 'quickActionOverview'
  | 'noteView'

export type activeMenuAction =
  | 'showOverview'
  | 'showNoteView'


const actionToState: Record<activeMenuAction, activeMenuView> = {
  showOverview: 'quickActionOverview',
  showNoteView: 'noteView',
};

@Component({
  selector: 'app-quickaction',
  imports: [TextNoteComponent, LucideArrowLeft, LucideSquarePen, LucideX],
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
