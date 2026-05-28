export interface CreateChecklistInstanceRequest {
  checklistId: number;
  folderId: number;
}

export interface UpdateChecklistItemInstanceRequest {
  id: number;
  isCompleted: boolean;
  comments: string[] | null;
}

export interface ChecklistItemInstanceResponse {
  id: number;
  name: string;
  isCompleted: boolean;
  comments: string[] | null;
}

export interface ChecklistInstanceResponse {
  id: number;
  name: string;
  isCompleted: boolean;
  folderId: number;
  createdAt: string;
  editedAt: string;
  itemInstances?: ChecklistItemInstanceResponse[];
  comments: string[] | null;
}
