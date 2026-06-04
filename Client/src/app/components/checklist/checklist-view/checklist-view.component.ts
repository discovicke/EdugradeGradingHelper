import {Component, inject, input, output, signal} from '@angular/core';
import {ChecklistInstanceService} from '../../../services/checklist-instance.service';
import {FormsModule} from '@angular/forms';
import {ChecklistInstance, ChecklistItemInstance} from '../../../models/checklist-instance-models';
import { LucideChevronDown, LucideChevronUp, LucideMessageSquare, LucideX } from '@lucide/angular';

@Component({
  selector: 'app-checklist-view',
  imports: [
    FormsModule,
    LucideChevronDown,
    LucideChevronUp,
    LucideMessageSquare,
    LucideX
  ],
  templateUrl: './checklist-view.component.html',
  styleUrl: './checklist-view.component.scss',
})
export class ChecklistViewComponent {
  service = inject(ChecklistInstanceService);

  isCommentsCollapsed = signal(true);
  expandedItemComments = signal<Set<number>>(new Set());

  expandItemComments(id: number) {
    this.expandedItemComments.update(set => {
      set.add(id);
      return new Set(set);
    });
  }

  collapseItemComments(id: number) {
    this.expandedItemComments.update(set => {
      set.delete(id);
      return new Set(set);
    });
  }

  isOpen = input(false);
  close = output<void>();
  checklistUpdated = output<void>();
  checklistInstanceId = input<number | null>(null);

  currentChecklist = this.service.currentChecklistInstance;

  async ngOnInit() {
    const id = this.checklistInstanceId();
    if (id !== null && id !== undefined) {
      const checklistInstance = await this.service.getChecklistInstanceById(id);
      this.currentChecklist.set(checklistInstance);
    }
  }

  async updateCheckbox() {
    const checklist = this.currentChecklist();
    if (!checklist) return;

    const allCompleted = checklist.itemInstances!.every(i => i.isCompleted);
    const updatedChecklist = {
      ...checklist,
      isCompleted: allCompleted
    };

    this.currentChecklist.set(updatedChecklist);

    await this.service.editCheckListInstance(updatedChecklist, []);
    this.checklistUpdated.emit();
  }

  async saveListComment(input: HTMLInputElement) {
    const comment = input.value.trim();

    if(!comment) return;

    const updatedChecklist = {
      ...this.currentChecklist(),
      comments: [...(this.currentChecklist()?.comments ?? []), comment]
    } as ChecklistInstance;

    this.currentChecklist.set(updatedChecklist);

    await this.service.editCheckListInstance(updatedChecklist, []);
    this.checklistUpdated.emit();

    input.value = '';
  }
  async saveComment(item: ChecklistItemInstance, input: HTMLInputElement) {
    const comment = input.value.trim();
    if (!comment) return;

    const checklist = this.currentChecklist();
    if (!checklist) return;

    const updatedItems = checklist.itemInstances!.map(i => {
      if (i.id !== item.id) return i;

      return {
        ...i,
        comments: [...(i.comments ?? []), comment]
      };
    });

    const updatedChecklist = {
      ...checklist,
      itemInstances: updatedItems
    };

    this.currentChecklist.set(updatedChecklist);
    this.expandItemComments(item.id);

    await this.service.editCheckListInstance(updatedChecklist, []);
    this.checklistUpdated.emit();

    input.value = '';
  }
}
