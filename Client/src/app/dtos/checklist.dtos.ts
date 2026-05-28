// ===== Request-typer (skickas till backend) =====

export interface CreateChecklistRequest {
  name: string;
  items: CreateChecklistItemRequest[];
}

export interface CreateChecklistItemRequest {
  name: string;
  isCompleted: boolean;
  comments: string[];
}

export interface UpdateChecklistItemRequest {
  id: number;
  name: string;
  isCompleted: boolean;
  comments: string[];
}

export interface UpdateChecklistRequest {
  name: string;
  isCompleted: boolean;
  comments: string[];
  newItems: CreateChecklistItemRequest[];
  existingItems: UpdateChecklistItemRequest[];
}

// ===== Response-typer (kommer från backend, vi bör hålla dessa synkade gentemot backend DTOer) =====

export interface ChecklistItemResponse {
  id: number;
  name: string;
  isCompleted: boolean;
  comments: string[];
}

export interface ChecklistResponse {
  id: number;
  name: string;
  isCompleted: boolean;
  comments: string[];
  createdAt: string;
  editedAt: string;
  items: ChecklistItemResponse[];
}

