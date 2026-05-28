import { Component, computed, inject, input } from '@angular/core';
import { ChecklistService } from '../../services/checklist.service';
import type { Checklist } from '../../models/checklist.models';

@Component({
  selector: 'app-checklist',
  imports: [],
  templateUrl: './checklist.component.html',
  styleUrl: './checklist.component.scss',
})
export class ChecklistComponent {
  service = inject(ChecklistService);
  item = input.required<Checklist>();

  name = computed(() => this.item().name);
  items = computed(() => this.item().items ?? []);
  comments = computed(() => this.item().comments ?? []);
  isCompleted = computed(() => this.item().isCompleted);

  // async onItemToggle(toggledItem: ChecklistItem) {
  //   if (!toggledItem) return;

  //   const updatedItems = this.items().map((i) =>
  //     i.id === toggledItem.id
  //       ? { ...i, isCompleted: !i.isCompleted }
  //       : i,
  //   );

  //   const updated: Checklist = {
  //     ...this.item(),
  //     items: updatedItems,
  //     isCompleted: updatedItems.every((i) => i.isCompleted),
  //   };
  //   await this.service.editChecklist(this.item().id, updated);
  // }
}
