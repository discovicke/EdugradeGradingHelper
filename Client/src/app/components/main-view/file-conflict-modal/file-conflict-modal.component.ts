import { Component, input, output, signal, effect } from '@angular/core';
import { ConflictEnum } from '../../../models/conflict-enum.models';
import { LucideAlertTriangle, LucideFileUp, LucideCopy, LucideType, LucideX } from '@lucide/angular';

@Component({
  selector: 'app-file-conflict-modal',
  standalone: true,
  imports: [LucideAlertTriangle, LucideFileUp, LucideCopy, LucideType, LucideX],
  templateUrl: './file-conflict-modal.component.html',
  styleUrl: './file-conflict-modal.component.scss'
})
export class FileConflictModalComponent {
  fileName = input.required<string>();
  
  resolve = output<{ action: ConflictEnum, newName?: string }>();
  cancel = output<void>();

  ConflictEnum = ConflictEnum;
  manualName = signal('');
  showManualInput = signal(false);
  manualNameError = signal('');

  constructor() {
    effect(() => {
      this.manualName.set(this.fileName());
      this.manualNameError.set('');
    });
  }

  onOverwrite() {
    this.resolve.emit({ action: ConflictEnum.Overwrite });
  }

  onAutoRename() {
    this.resolve.emit({ action: ConflictEnum.AutoRename });
  }

  onManualRename() {
    this.showManualInput.set(true);
    this.manualNameError.set('');
  }

  confirmManualRename() {
    const newName = this.manualName().trim();
    if (newName === this.fileName()) {
      this.manualNameError.set('Du måste välja ett annat namn än det ursprungliga.');
      return;
    }
    this.manualNameError.set('');
    if (newName) {
      this.resolve.emit({ action: ConflictEnum.ManualRename, newName });
    }
  }

  onCancel() {
    this.cancel.emit();
  }
}
