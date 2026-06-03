import { Component, inject } from '@angular/core';
import { ToastService } from '../../services/toast.service';
import { ToastItemComponent } from './toast-item/toast-item.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [CommonModule, ToastItemComponent],
  templateUrl: './toast-container.component.html',
  styleUrl: './toast-container.component.scss'
})
export class ToastContainerComponent {
  toastService = inject(ToastService);
  toasts = this.toastService.toasts;

  remove(id: string) {
    this.toastService.remove(id);
  }
}
