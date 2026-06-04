import { Injectable, inject, signal } from '@angular/core';
import { Subject, defer, retry, catchError, EMPTY } from 'rxjs';
import { mergeMap } from 'rxjs/operators';
import { ApiService, UploadFileResponse } from './api.service';
import { ToastService } from './toast.service';
import { ConflictEnum } from '../models/conflict-enum.models';
import { ConflictRequest } from '../dtos/conflict.dtos';

export type UploadState = 'queued' | 'uploading' | 'completed' | 'failed' | 'retrying';

export interface UploadItem {
    id: string;
    file: File;
    parentId: number | null;
    progress: number;
    state: UploadState;
    errorMessage?: string;
    serverData?: UploadFileResponse;
    conflictResolution?: ConflictEnum;
    existingFileId?: number;
}

@Injectable({
    providedIn: 'root'
})
export class UploadQueueService {
    private apiService = inject(ApiService);
    private toastService = inject(ToastService);

    private _queue = signal<UploadItem[]>([]);
    public queue = this._queue.asReadonly();

    private uploadSubject = new Subject<UploadItem>();

    public uploadCompleted = new Subject<void>();

    constructor() {
        console.log('UploadQueueService constructor');
        this.initQueueProcessor();
    }

    private initQueueProcessor() {
        this.uploadSubject.pipe(
            mergeMap((item) => {
                console.log('mergeMap processing:', item.file.name);
                try {
                    this.updateItemState(item.id, { state: 'uploading', progress: 0 });
                    const toastId = this.toastService.startUpload(item.file.name);
                    console.log('toast created:', toastId);

                    return defer(() => this.executeUpload(item, toastId)).pipe(
                        retry({
                            count: 3,
                            delay: (_error, retryCount) => {
                                this.updateItemState(item.id, { state: 'retrying', errorMessage: `Försöker igen (${retryCount}/3)...` });
                                this.toastService.updateUploadProgress(toastId, -1);
                                return new Promise(resolve => setTimeout(resolve, 2000));
                            }
                        }),
                        catchError(() => {
                            this.updateItemState(item.id, { state: 'failed', errorMessage: 'Misslyckades efter flera försök.' });
                            this.toastService.finishUpload(toastId, false);

                            setTimeout(() => {
                                this._queue.update(items => items.filter(i => i.id !== item.id));
                            }, 5000);

                            return EMPTY;
                        })
                    );
                } catch (e) {
                    console.error('Kunde inte starta uppladdning för', item.file.name, e);
                    this.updateItemState(item.id, { state: 'failed', errorMessage: 'Ett oväntat fel uppstod.' });
                    return EMPTY;
                }
            }, 3)
        ).subscribe({
            next: () => {},
            error: (e) => console.error('Upload queue processor error', e),
            complete: () => console.log('Upload queue processor completed (unexpected)')
        });
        console.log('UploadQueueService: processor subscribed');
    }

    private async executeUpload(item: UploadItem, toastId: string) {
        let result: UploadFileResponse;

        if (item.conflictResolution === ConflictEnum.Overwrite && item.existingFileId) {
            const request: ConflictRequest = {
                id: item.existingFileId,
                name: item.file.name,
                parentId: item.parentId ?? 0,
                conflictEnum: item.conflictResolution
            };
            this.toastService.updateUploadProgress(toastId, 30);
            result = await this.apiService.overwriteFile(item.file, request);
            this.toastService.updateUploadProgress(toastId, 100);
        } else {
            result = await this.apiService.uploadFile(
                item.file,
                item.parentId,
                item.conflictResolution,
                (progress) => {
                    if (this.getItemState(item.id) === 'uploading') {
                        this.updateItemState(item.id, { progress });
                        this.toastService.updateUploadProgress(toastId, progress);
                    }
                }
            );
        }

        this.updateItemState(item.id, { state: 'completed', progress: 100, serverData: result });
        this.toastService.finishUpload(toastId, true);
        this.uploadCompleted.next();

        setTimeout(() => {
            this._queue.update(items => items.filter(i => i.id !== item.id));
        }, 3000);

        return result;
    }

    public enqueueFile(
        file: File,
        parentId: number | null,
        conflictResolution?: ConflictEnum,
        existingFileId?: number
    ) {
        if (conflictResolution === ConflictEnum.ManualRename) {
            return;
        }

        const id = typeof crypto?.randomUUID === 'function' ? crypto.randomUUID() : Math.random().toString(36).substring(2, 9);
        const item: UploadItem = {
            id,
            file,
            parentId,
            progress: 0,
            state: 'queued',
            conflictResolution,
            existingFileId
        };

        this._queue.update(current => [...current, item]);
        console.log('enqueueFile: pushing to uploadSubject', item.file.name);
        this.uploadSubject.next(item);
        console.log('enqueueFile: after next()');
    }

    private updateItemState(id: string, updates: Partial<UploadItem>) {
        this._queue.update(items =>
            items.map(item => item.id === id ? { ...item, ...updates } : item)
        );
    }

    private getItemState(id: string): UploadState | null {
        return this._queue().find(i => i.id === id)?.state ?? null;
    }

    public clearCompleted() {
        this._queue.update(items => items.filter(i => i.state !== 'completed'));
    }
}