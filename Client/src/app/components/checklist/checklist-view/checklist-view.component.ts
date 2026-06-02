import {Component, inject} from '@angular/core';
import {Router} from '@angular/router';
import {ChecklistInstanceService} from '../../../services/checklist-instance.service';
import {FormsModule} from '@angular/forms';
import {ChecklistInstance, ChecklistItemInstance} from '../../../models/checklist-instance-models';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-checklist-view',
  imports: [
    FormsModule
  ],
  templateUrl: './checklist-view.component.html',
  styleUrl: './checklist-view.component.scss',
})
export class ChecklistViewComponent {
  router = inject(Router);
  service = inject(ChecklistInstanceService);
  route = inject(ActivatedRoute);

  currentChecklist = this.service.currentChecklistInstance;

  async ngOnInit() {

    const id = Number(this.route.snapshot.paramMap.get('instanceId'));

    if (id !== null) {
      const checklistInstance = await this.service.getChecklistInstanceById(id);
      this.currentChecklist.set(checklistInstance);
    }
  }

  async updateCheckbox(item: ChecklistItemInstance) {
    const checklist = this.currentChecklist();
    if (!checklist) return;

    const updatedItems = checklist.itemInstances!.map(i => {
      if (i.id !== item.id) return i;

      return {
        ...i,
        isCompleted: !i.isCompleted,
      };
    });

    const allCompleted = updatedItems.every(i => i.isCompleted);
    const updatedChecklist = {
      ...checklist,
      itemInstances: updatedItems,
      isCompleted: allCompleted
    };

    this.currentChecklist.set(updatedChecklist);

    await this.service.editCheckListInstance(updatedChecklist, []);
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

    await this.service.editCheckListInstance(updatedChecklist, []);

    input.value = '';
  }
}
