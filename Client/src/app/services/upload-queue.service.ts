import { Injectable, computed, inject, signal } from '@angular/core';
import { Subject, defer, from, retry, catchError, EMPTY } from 'rxjs';
import { mergeMap } from 'rxjs/operators';
import { ApiService, UploadFileResponse } from './api.service';

export type UploadState = 'queued' | 'uploading' | 'completed' | 'failed' | 'retrying';

export interface UploadItem {
  id: string; // Internt ID för kön
  file: File;
  parentId: number | null;
  progress: number;
  state: UploadState;
  errorMessage?: string;
  serverData?: UploadFileResponse;
}

@Injectable({
  providedIn: 'root'
})
export class UploadQueueService {
  private apiService = inject(ApiService);

  // Signal som håller hela state för kön
  private _queue = signal<UploadItem[]>([]);
  public queue = this._queue.asReadonly();

  private uploadSubject = new Subject<UploadItem>();

  public uploadCompleted = new Subject<void>();

  constructor() {
    this.initQueueProcessor();
  }

