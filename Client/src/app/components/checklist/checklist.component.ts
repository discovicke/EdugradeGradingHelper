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
}
