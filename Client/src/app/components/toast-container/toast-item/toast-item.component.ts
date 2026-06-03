import { Component, input, output } from '@angular/core';
import { Toast } from '../../../services/toast.service';
import { CommonModule } from '@angular/common';
import { LucideCheckCircle, LucideAlertCircle, LucideInfo, LucideUpload, LucideX } from '@lucide/angular';

@Component({
  selector: 'app-toast-item',
  standalone: true,
  imports: [CommonModule, LucideCheckCircle, LucideAlertCircle, LucideInfo, LucideUpload, LucideX],
  templateUrl: './toast-item.component.html',
  styleUrl: './toast-item.component.scss'
})
export class ToastItemComponent {
  toast = input.required<Toast>();
  close = output<string>();

  onClose() {
    this.close.emit(this.toast().id);
  }
}
