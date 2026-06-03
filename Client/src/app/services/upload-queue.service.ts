import { Injectable, inject, signal } from '@angular/core';
import { Subject, defer, retry, catchError, EMPTY } from 'rxjs';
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
                        delay: (_error, retryCount) => {
                            this.updateItemState(item.id, { state: 'retrying', errorMessage: `Försöker igen (Försök ${retryCount} av 3)...` });
                            return new Promise(resolve => setTimeout(resolve, 2000)); // Väntar 2 sek mellan försöken
                        }
                    }),
                    catchError(() => {
                        this.updateItemState(item.id, { state: 'failed', errorMessage: 'Misslyckades efter flera försök.' });

                        setTimeout(() => {
                            this._queue.update(items => items.filter(i => i.id !== item.id));
                        }, 5000);

                        return EMPTY; 
                    })
                );
            }, 3) // Max 3 samtidiga uppladdningar
        ).subscribe();
    }


    private async executeUpload(item: UploadItem) {
        const result = await this.apiService.uploadFile(item.file, item.parentId, (progress) => {

            if (this.getItemState(item.id) === 'uploading') {
                this.updateItemState(item.id, { progress });
            }
        });

        this.updateItemState(item.id, { state: 'completed', progress: 100, serverData: result });
        this.uploadCompleted.next();

        setTimeout(() => {
            this._queue.update(items => items.filter(i => i.id !== item.id));
        }, 3000);

        return result;
    }

    // Anropas från MainView när användaren väljer filer
    public enqueueFiles(files: FileList | File[], parentId: number | null) {
        const newItems: UploadItem[] = Array.from(files).map(file => ({
            id: crypto.randomUUID(), // Skapa ett unikt ID för kön
            file,
            parentId,
            progress: 0,
            state: 'queued'
        }));

        this._queue.update(current => [...current, ...newItems]);

        newItems.forEach(item => this.uploadSubject.next(item));
    }

    // Hjälpmetod för att uppdatera state i vår signal
    private updateItemState(id: string, updates: Partial<UploadItem>) {
        this._queue.update(items =>
            items.map(item => item.id === id ? { ...item, ...updates } : item)
        );
    }

    private getItemState(id: string): UploadState | null {
        return this._queue().find(i => i.id === id)?.state ?? null;
    }

    // Rensar kön på filer som är klara
    public clearCompleted() {
        this._queue.update(items => items.filter(i => i.state !== 'completed'));
    }
}