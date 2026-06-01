import { Component, inject } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';

@Component({
  selector: 'app-summary',
  imports: [],
  templateUrl: './summary.component.html',
  styleUrl: './summary.component.scss',
})
export class SummaryComponent {
  previewState = inject(PreviewStateService);
  closeSummary() {
    this.previewState.toggleSummary(false);
  }

}
