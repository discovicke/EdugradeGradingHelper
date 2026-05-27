import {Component, input, output} from '@angular/core';

@Component({
  selector: 'app-preview-window',
  imports: [],
  templateUrl: './preview-window.component.html',
  styleUrl: './preview-window.component.scss',
})
export class PreviewWindowComponent {
  isOpen = input(false);
  fileName = input('');
  isLoading = input(false);
  previewUrl = input<string | null>(null);
  previewText = input<string | null>(null);
  errorMessage  = input<string | null>(null);
  canPreview = input(false);

  close = output<void>();
  download = output<void>();
}
