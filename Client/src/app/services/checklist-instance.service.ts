import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ChecklistInstance } from '../models/checklist-instance-models';
import {
  ChecklistInstanceResponse,
  CreateChecklistInstanceRequest,
  CreateChecklistItemInstanceRequest,
  UpdateChecklistInstanceRequest,
  UpdateChecklistItemInstanceRequest,
} from '../dtos/checklist-instance.dtos';
import { FolderStateService } from './folder-state.service';

@Injectable({
  providedIn: 'root',
})
export class ChecklistInstanceService {
  http = inject(HttpClient);
  folderState = inject(FolderStateService);

  checklistInstances = signal<ChecklistInstance[]>([]);
  currentChecklistInstance = signal<ChecklistInstance | null>(null);

  // ==== Mapping DTO -> Domän =====

  toChecklistInstance(dto: ChecklistInstanceResponse): ChecklistInstance {
    return {
      id: dto.id,
      name: dto.name,
      isCompleted: dto.isCompleted,
      folderId: dto.folderId,
      createdAt: dto.createdAt,
      editedAt: dto.editedAt,
      itemInstances: dto.itemInstances,
      comments: dto.comments,

    };
  }

  // ==== Mapping Domän -> Request DTOs =====

  toUpdateItemRequest(item: {
    id: number;
    name: string;
    isCompleted: boolean;
    comments: string[] | null;
  }): UpdateChecklistItemInstanceRequest {
    return {
      id: item.id,
      name: item.name,
      isCompleted: item.isCompleted,
      comments: item.comments,
    };
  }

  async deleteChecklistInstance(id: number) {
    const folderId = this.folderState.currentFolderId();
    if (!id || !folderId) return;

    await firstValueFrom(this.http.delete(`/api/checklist-instances/${id}`));

    await this.getChecklistInstances(folderId);
  }

  async getChecklistInstances(folderId: number, noSignal?: boolean): Promise<ChecklistInstance[]> {
    if (!folderId) return [];
    const response = await firstValueFrom(
      this.http.get<ChecklistInstanceResponse[]>(`/api/checklist-instances`, {
        params: { folderId },
      }),
    );

    if (!response) {
      throw new Error('Failed to get ChecklistInstances');
    }

    const checklistInstances = response.map((dto) => this.toChecklistInstance(dto));

    if (!noSignal) {
      this.checklistInstances.set(checklistInstances);
    }
    
    return checklistInstances;
  }

  async getChecklistInstanceById(id: number): Promise<ChecklistInstance> {
    const response = await firstValueFrom(
      this.http.get<ChecklistInstanceResponse>(`/api/checklist-instances/${id}`),
    );
    if (!response) {
      throw new Error('Failed to get ChecklistInstanceById');
    }
    return this.toChecklistInstance(response);
  }

  async editCheckListInstance(
    currentChecklistInstance: ChecklistInstance,
    newItems: CreateChecklistItemInstanceRequest[],
  ): Promise<ChecklistInstance> {
    const id = currentChecklistInstance.id;

    const request: UpdateChecklistInstanceRequest = {
      name: currentChecklistInstance.name,
      isCompleted: currentChecklistInstance.isCompleted,
      comments: currentChecklistInstance.comments,
      newItems: newItems.length > 0 ? newItems : null,
      existingItems: (currentChecklistInstance.itemInstances ?? []).map((item) =>
        this.toUpdateItemRequest(item),
      ),
    };

    const response = await firstValueFrom(
      this.http.put<ChecklistInstanceResponse>(`/api/checklist-instances/${id}`, request),
    );

    if (!response) {
      throw new Error('Failed to update ChecklistInstance');
    }

    const updated = this.toChecklistInstance(response);
    this.checklistInstances.update((list) =>
      list.map((cli) => (cli.id === updated.id ? updated : cli)),
    );
    this.currentChecklistInstance.update((current) =>
      current?.id === updated.id ? updated : current,
    );
    return updated;
  }

  async createChecklistInstance(
    request: CreateChecklistInstanceRequest,
  ): Promise<ChecklistInstance> {
    const response = await firstValueFrom(
      this.http.post<ChecklistInstanceResponse>(`/api/checklist-instances`, request),
    );

    if (!response) {
      throw new Error('Failed to create ChecklistInstance');
    }

    const checklistInstance = this.toChecklistInstance(response);
    this.checklistInstances.update((list) => [...list, checklistInstance]);
    return checklistInstance;
  }

  async getRelevantChecklistInstances(folderId: number) {
    return await firstValueFrom(
      this.http.get<ChecklistInstanceResponse[]>(
        `/api/checklist-instances/relevant`, {
        params: { folderId }
      }
      )
    );
  }
}
