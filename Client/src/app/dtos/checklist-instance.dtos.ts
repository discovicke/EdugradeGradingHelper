export interface CreateChecklistInstanceRequest {
  checklistId: number;
  folderId: number;
}

// Nya items som ska skapas (inget Id)
export interface CreateChecklistItemInstanceRequest {
  name: string;
  isCompleted: boolean;
  comments: string[] | null;
}

// Befintliga items som ska uppdateras (har Id)
export interface UpdateChecklistItemInstanceRequest {
  id: number;
  name: string;
  isCompleted: boolean;
  comments: string[] | null;
}

export interface UpdateChecklistInstanceRequest {
  name: string;
  isCompleted: boolean;
  comments: string[] | null;
  newItems: CreateChecklistItemInstanceRequest[] | null;
  existingItems: UpdateChecklistItemInstanceRequest[] | null;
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
  folderName?: string;
}
