export interface ChecklistInstance {
  id: number;
  name: string;
  isCompleted: boolean;
  folderId: number;
  createdAt: string;
  editedAt: string;
  itemInstances?: ChecklistItemInstance[];
}

export interface ChecklistItemInstance {
  id: number;
  name: string;
  isCompleted: boolean;
  comments: string[] | null;
}
