import { Component, computed, input } from '@angular/core';
import type { ChecklistItem } from '../../../models/checklist.models';

@Component({
  selector: 'app-checklist-item',
  imports: [],
  templateUrl: './checklist-item.component.html',
  styleUrl: './checklist-item.component.scss',
})
export class ChecklistItemComponent {
  item = input.required<ChecklistItem>();

  name = computed(() => this.item().name);
  isCompleted = computed(() => this.item().isCompleted);
  comments = computed(() => this.item().comments ?? []);
}
