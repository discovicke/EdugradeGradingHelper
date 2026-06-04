import {
  LucideArrowLeft,
  LucideChevronDown,
  LucideFolder,
  LucideHouse,
  LucideNotebookText,
  LucideHardDriveDownload,
} from '@lucide/angular';
import { Component, inject, input, output, signal } from '@angular/core';
import { PreviewStateService } from '../../services/preview-state.service';


export interface HeaderSiblingFolder {
  id: number;
  name: string;
}

@Component({
  selector: 'app-main-header',
  imports: [LucideArrowLeft, LucideNotebookText, LucideChevronDown, LucideFolder, LucideHouse, LucideHardDriveDownload],
  templateUrl: './main-header.component.html',
  styleUrl: './main-header.component.scss',
})
export class MainHeaderComponent {
  canGoBack = input(false);
  parentPathLabel = input('');
  showCollapsedPathMarker = input(false);
  currentPathLabel = input('Start');
  siblings = input<HeaderSiblingFolder[]>([]);
  previewState = inject(PreviewStateService);
  canDownloadArchive = input(false);
  canShowSummary = input(false);
  isArchiveDownloading = input(false);
  archiveDownloadProgress = input<number | null>(null);

  isSiblingMenuOpen = signal(false);

  backClicked = output<void>();
  rootClicked = output<void>();
  parentClicked = output<void>();
  quickActionsClicked = output<void>();
  archiveClicked = output<void>();
  siblingSelected = output<number>();

  toggleSiblingMenu() {
    this.isSiblingMenuOpen.update((open) => !open);
  }

  closeSiblingMenu() {
    this.isSiblingMenuOpen.set(false);
  }

  onSelectSibling(folderId: number) {
    this.siblingSelected.emit(folderId);
    this.closeSiblingMenu();
  }
  showSummaryEvent = output<void>();
  onShowSummary(): void {
    this.showSummaryEvent.emit();
  }
}
