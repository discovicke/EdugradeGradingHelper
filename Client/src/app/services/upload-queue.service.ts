import { Injectable, inject, signal } from '@angular/core';
import { Subject, defer, retry, catchError, EMPTY } from 'rxjs';
import { mergeMap } from 'rxjs/operators';
import { ApiService, UploadFileResponse } from './api.service';
import { ToastService } from './toast.service';
import { ChecklistInstanceService } from './checklist-instance.service';
import { ConflictEnum } from '../models/conflict-enum.models';
import { ConflictRequest } from '../dtos/conflict.dtos';
import { CreateChecklistInstanceRequest } from '../dtos/checklist-instance.dtos';

export type UploadState = 'queued' | 'uploading' | 'completed' | 'failed' | 'retrying';
export type QueueItemType = 'file' | 'checklist';

export interface UploadItem {
    id: string;
    type: QueueItemType;
    file?: File;
    parentId: number | null;
    progress: number;
    state: UploadState;
    errorMessage?: string;
    serverData?: UploadFileResponse;
    conflictResolution?: ConflictEnum;
    existingFileId?: number;
    checklistId?: number;
    checklistName?: string;
}

@Injectable({
    providedIn: 'root'
})
export class UploadQueueService {
    private apiService = inject(ApiService);
    private toastService = inject(ToastService);
    private checklistInstanceService = inject(ChecklistInstanceService);

    private _queue = signal<UploadItem[]>([]);
    public queue = this._queue.asReadonly();

    private uploadSubject = new Subject<UploadItem>();

    public uploadCompleted = new Subject<void>();
    public checklistCompleted = new Subject<void>();

    constructor() {
        console.log('UploadQueueService constructor');
        this.initQueueProcessor();
    }

    private initQueueProcessor() {
        this.uploadSubject.pipe(
            mergeMap((item) => {
                const displayName = item.type === 'file' ? item.file!.name : (item.checklistName ?? 'Checklista');
                console.log('mergeMap processing:', displayName);
                try {
                    this.updateItemState(item.id, { state: 'uploading', progress: 0 });
                    const toastId = this.toastService.startUpload(displayName);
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
                            const current = this._queue().find(i => i.id === item.id);
                            const message = current?.errorMessage || 'Misslyckades efter flera försök.';
                            this.updateItemState(item.id, { state: 'failed', errorMessage: message });
                            this.toastService.finishUpload(toastId, false, message);

                            setTimeout(() => {
                                this._queue.update(items => items.filter(i => i.id !== item.id));
                            }, 5000);

                            return EMPTY;
                        })
                    );
                } catch (e) {
                    console.error('Kunde inte starta process för', displayName, e);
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
        if (item.type === 'checklist') {
            return this.executeChecklistUpload(item, toastId);
        }

        return this.executeFileUpload(item, toastId);
    }

    private async executeFileUpload(item: UploadItem, toastId: string) {
        let result: UploadFileResponse;

        if (item.conflictResolution === ConflictEnum.Overwrite && item.existingFileId) {
            const request: ConflictRequest = {
                id: item.existingFileId,
                name: item.file!.name,
                parentId: item.parentId ?? 0,
                conflictEnum: item.conflictResolution
            };
            this.toastService.updateUploadProgress(toastId, 30);
            result = await this.apiService.overwriteFile(item.file!, request);
            this.toastService.updateUploadProgress(toastId, 100);
        } else {
            result = await this.apiService.uploadFile(
                item.file!,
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

    private async executeChecklistUpload(item: UploadItem, toastId: string) {
        if (!item.checklistId || !item.parentId) {
            this.updateItemState(item.id, { state: 'failed', progress: 0, errorMessage: 'checklistId eller folderId saknas.' });
            this.toastService.finishUpload(toastId, false, 'Ett oväntat fel uppstod.');
            setTimeout(() => {
                this._queue.update(items => items.filter(i => i.id !== item.id));
            }, 5000);
            return;
        }

        const request: CreateChecklistInstanceRequest = {
            checklistId: item.checklistId,
            folderId: item.parentId,
        };

        this.toastService.updateUploadProgress(toastId, 30);
        this.updateItemState(item.id, { progress: 30 });

        try {
            await this.checklistInstanceService.createChecklistInstance(request);
        } catch (error: any) {
            if (error.status === 409) {
                this.updateItemState(item.id, { state: 'failed', progress: 0, errorMessage: 'Denna checklista finns redan i mappen.' });
                this.toastService.finishUpload(toastId, false, 'Denna checklista finns redan i mappen.');
                setTimeout(() => {
                    this._queue.update(items => items.filter(i => i.id !== item.id));
                }, 5000);
                return;
            }
            if (error.status === 400) {
                this.updateItemState(item.id, { state: 'failed', progress: 0, errorMessage: 'Ogiltig begäran. Kontrollera att checklistan och mappen finns.' });
                this.toastService.finishUpload(toastId, false, 'Ogiltig begäran. Kontrollera att checklistan och mappen finns.');
                setTimeout(() => {
                    this._queue.update(items => items.filter(i => i.id !== item.id));
                }, 5000);
                return;
            }
            throw error;
        }

        this.toastService.updateUploadProgress(toastId, 100);
        this.updateItemState(item.id, { state: 'completed', progress: 100 });
        this.toastService.finishUpload(toastId, true);
        this.checklistCompleted.next();

        setTimeout(() => {
            this._queue.update(items => items.filter(i => i.id !== item.id));
        }, 3000);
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
            type: 'file',
            file,
            parentId,
            progress: 0,
            state: 'queued',
            conflictResolution,
            existingFileId
        };

        this._queue.update(current => [...current, item]);
        console.log('enqueueFile: pushing to uploadSubject', item.file!.name);
        this.uploadSubject.next(item);
        console.log('enqueueFile: after next()');
    }

    public enqueueChecklist(
        checklistId: number,
        checklistName: string,
        folderId: number
    ) {
        const id = typeof crypto?.randomUUID === 'function' ? crypto.randomUUID() : Math.random().toString(36).substring(2, 9);
        const item: UploadItem = {
            id,
            type: 'checklist',
            parentId: folderId,
            progress: 0,
            state: 'queued',
            checklistId,
            checklistName,
        };

        this._queue.update(current => [...current, item]);
        console.log('enqueueChecklist: pushing to uploadSubject', checklistName);
        this.uploadSubject.next(item);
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