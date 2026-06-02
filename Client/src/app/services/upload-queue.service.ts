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

  // RxJS-motorn
  private initQueueProcessor() {
    this.uploadSubject.pipe(
      // mergeMap kontrollerar hur många filer som får laddas upp samtidigt
      mergeMap((item) => {
        // Uppdatera status till uploading när den får tillåtelse att starta
        this.updateItemState(item.id, { state: 'uploading', progress: 0 });

        return defer(() => this.executeUpload(item)).pipe(
          // Försöker ladda upp 3 gånger automatiskt innan den ger upp
          retry({
            count: 3,
            delay: (error, retryCount) => {
              this.updateItemState(item.id, { state: 'retrying', errorMessage: `Försöker igen (Försök ${retryCount} av 3)...` });
              return new Promise(resolve => setTimeout(resolve, 2000)); // Väntar 2 sek mellan försöken
            }
          }),
          // Om den kraschar 3 gånger i rad fångas felet här och sätter filen som failed.
          catchError((error) => {
            this.updateItemState(item.id, { state: 'failed', errorMessage: 'Misslyckades efter flera försök.' });
            return EMPTY; // Stoppa just denna fil, men låt kön fortsätta arbeta med nästa 
          })
        );
      }, 3) // Max 3 samtidiga uppladdningar
    ).subscribe();
  }


  private async executeUpload(item: UploadItem) {
    const result = await this.apiService.uploadFile(item.file, item.parentId, (progress) => {
      // Callback som anropas kontinuerligt av apiService
      if(this.getItemState(item.id) === 'uploading') {
         this.updateItemState(item.id, { progress });
      }
    });

    this.updateItemState(item.id, { state: 'completed', progress: 100, serverData: result });
    this.uploadCompleted.next(); 
    return result;
  }
