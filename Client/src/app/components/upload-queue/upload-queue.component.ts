import { Component, inject } from '@angular/core';
import { UploadQueueService } from '../../services/upload-queue.service';

@Component({
  selector: 'app-upload-queue',
  standalone: true,
  imports: [],
  templateUrl: './upload-queue.component.html',
  styleUrl: './upload-queue.component.scss'
})
export class UploadQueueComponent {
  // Gör servicen tillgänglig direkt i HTML-mallen
  public uploadQueueService = inject(UploadQueueService);
}