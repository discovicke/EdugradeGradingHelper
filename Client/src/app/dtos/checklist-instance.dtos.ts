export interface CreateChecklistInstanceRequest {
  checklistId: number;
  folderId: number;
}

export interface UpdateChecklistInstanceRequest {
  name: string;
  isCompleted: boolean;
  comments: string[] | null;
  items: ChecklistItemInstanceResponse[];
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
  comments: string[] | null;
  folderId: number;
  createdAt: string;
  editedAt: string;
  itemInstances?: ChecklistItemInstanceResponse[];
  comments: string[] | null;
}
