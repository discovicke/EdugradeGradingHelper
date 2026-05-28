import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import type { Checklist, ChecklistItem } from '../models/checklist.models';
import type {
  ChecklistResponse,
  CreateChecklistRequest,
  UpdateChecklistRequest,
  ChecklistItemResponse,
  CreateChecklistItemRequest,
  UpdateChecklistItemRequest,
} from '../dtos/checklist.dtos';

@Injectable({
  providedIn: 'root',
})
export class ChecklistService {
  http = inject(HttpClient);

  checklists = signal<Checklist[]>([]);
  currentChecklist = signal<Checklist | null>(null);

  // ===== Mappning DTO → Domän =====

  toChecklist(dto: ChecklistResponse): Checklist {
    return {
      id: dto.id,
      name: dto.name,
      isCompleted: dto.isCompleted,
      comments: dto.comments,
      items: dto.items.map((item) => this.toChecklistItem(item)),
    };
  }

  toChecklistItem(dto: ChecklistItemResponse): ChecklistItem {
    return {
      id: dto.id,
      name: dto.name,
      isCompleted: dto.isCompleted,
      comments: dto.comments,
    };
  }

  // ===== Mappning Domän → DTO =====

  toUpdateChecklistItemRequest(item: ChecklistItem): UpdateChecklistItemRequest {
    return {
      id: item.id,
      name: item.name,
      isCompleted: item.isCompleted,
      comments: item.comments,
    };
  }

  // ===== Publikt API — endast domänmodeller exponeras =====

  async deleteChecklist(id: number): Promise<void> {
    if (!id) return;

    await firstValueFrom(
      this.http.delete(`/api/checklists/${id}`)
    );

    await this.getChecklists();
  }

  async getChecklists(): Promise<Checklist[]> {
    const response = await firstValueFrom(
      this.http.get<ChecklistResponse[]>('/api/checklists')
    );

    if (!response) {
      throw new Error('Failed to get checklists');
    }

    const checklists = response.map((dto) => this.toChecklist(dto));
    this.checklists.set(checklists);
    return checklists;
  }

  async getChecklistById(id: number): Promise<Checklist> {
    const response = await firstValueFrom(
      this.http.get<ChecklistResponse>(`/api/checklists/${id}`)
    );

    if (!response) {
      throw new Error('Failed to get checklist');
    }

    return this.toChecklist(response);
  }

  async editChecklist(currentChecklist: Checklist, newChecklistItems: CreateChecklistItemRequest[]): Promise<Checklist> {
    const id = currentChecklist.id;

    const request: UpdateChecklistRequest = {
      name: currentChecklist.name,
      isCompleted: currentChecklist.isCompleted,
      comments: currentChecklist.comments,
      newItems: newChecklistItems,
      existingItems: currentChecklist.items.map((item) => this.toUpdateChecklistItemRequest(item)),
    };
    const response = await firstValueFrom(
      this.http.put<ChecklistResponse>(`/api/checklists/${id}`, request)
    );

    if (!response) {
      throw new Error('Failed to update checklist');
    }

    const updated = this.toChecklist(response);
    this.checklists.update((list) =>
      list.map((cl) => (cl.id === updated.id ? updated : cl))
    );
    this.currentChecklist.update((current) =>
      current?.id === updated.id ? updated : current
    );
    return updated;
  }

  async createChecklist(request: CreateChecklistRequest): Promise<Checklist> {
    const response = await firstValueFrom(
      this.http.post<ChecklistResponse>('/api/checklists', request)
    );

    if (!response) {
      throw new Error('Failed to create checklist');
    }

    const checklist = this.toChecklist(response);
    this.checklists.update((list) => [...list, checklist]);
    return checklist;
  }
}
