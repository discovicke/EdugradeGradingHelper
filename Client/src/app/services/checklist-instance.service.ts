import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {firstValueFrom} from 'rxjs';
import {ChecklistInstance} from '../models/checklist-instance-models';
import {ChecklistInstanceResponse} from '../dtos/checklist-instance.dtos';

@Injectable({
  providedIn: 'root',
})
export class ChecklistInstanceService {
  http = inject(HttpClient);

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
   }
 }

async deleteChecklistInstance(id: number) {
  if (!id) return;

  await firstValueFrom(
    this.http.delete(`/api/checklists/instances/${id}`),
  );

  await this.getChecklistInstances();
}

async getChecklistInstances(): Promise<ChecklistInstance[]> {
  const response = await firstValueFrom(
    this.http.get<ChecklistInstanceResponse[]>(`/api/checklists/instances`),
  );

  if(!response) {
    throw new Error('Failed to get ChecklistInstances');
  }
  return this.toChecklistInstance(response);
}

}
