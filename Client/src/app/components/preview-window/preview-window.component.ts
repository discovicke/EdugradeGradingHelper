import {Component, computed, inject, input, output} from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { LucideDownload, LucideX } from '@lucide/angular';

@Component({
  selector: 'app-preview-window',
  imports: [LucideDownload, LucideX],
  templateUrl: './preview-window.component.html',
  styleUrl: './preview-window.component.scss',
})
export class PreviewWindowComponent {
  private readonly sanitizer = inject(DomSanitizer);

  isOpen = input(false);
  fileName = input('');
  fileExtension = input('');
  isLoading = input(false);
  previewUrl = input<string | null>(null);
  previewText = input<string | null>(null);
  errorMessage  = input<string | null>(null);
  canPreview = input(false);

  safePdfUrl = computed(() => {
    const url = this.previewUrl();
    if (!url) {
      return null;
    }

    return this.sanitizer.bypassSecurityTrustResourceUrl(url);
  });

  close = output<void>();
  download = output<void>();
}
