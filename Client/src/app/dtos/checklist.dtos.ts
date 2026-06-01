// ===== Request-typer (skickas till backend) =====

export interface CreateChecklistRequest {
  name: string;
  items: CreateChecklistItemRequest[];
}

export interface CreateChecklistItemRequest {
  name: string;
}

export interface UpdateChecklistItemRequest {
  id: number;
  name: string;
}

export interface UpdateChecklistRequest {
  name: string;
  newItems: CreateChecklistItemRequest[];
  existingItems: UpdateChecklistItemRequest[];
}

// ===== Response-typer (kommer från backend, vi bör hålla dessa synkade gentemot backend DTOer) =====

export interface ChecklistItemResponse {
  id: number;
  name: string;
}

export interface ChecklistResponse {
  id: number;
  name: string;
  createdAt: string;
  editedAt: string;
  items: ChecklistItemResponse[];
}

