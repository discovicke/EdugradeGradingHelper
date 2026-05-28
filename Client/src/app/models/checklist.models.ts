// ===== Domänmodeller – används internt i state/komponenter =====

export interface Checklist {
  id: number;
  name: string;
  items: ChecklistItem[];
  isCompleted: boolean;
  comments: string[];
}

export interface ChecklistItem {
  // Använd inte denna när vi skapar nya items,då id genereras av backend. 
  // Använd istället CreateChecklistItemRequest för det.
  id: number;
  name: string;
  isCompleted: boolean;
  comments: string[];
}
