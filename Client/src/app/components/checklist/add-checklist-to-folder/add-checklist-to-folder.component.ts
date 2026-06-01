import { Component, inject, input, OnInit, signal } from '@angular/core';
import {ChecklistService} from '../../../services/checklist.service';
import {PreviewStateService} from '../../../services/preview-state.service';
import {Checklist} from '../../../models/checklist.models';
import {CreateChecklistInstanceRequest} from '../../../dtos/checklist-instance.dtos';
import {ChecklistInstanceService} from '../../../services/checklist-instance.service';
import { AddCardComponent } from '../../add-card/add-card.component';

@Component({
  selector: 'app-add-checklist-to-folder',
  imports: [AddCardComponent],
  templateUrl: './add-checklist-to-folder.component.html',
  styleUrl: './add-checklist-to-folder.component.scss',
})
export class AddChecklistToFolderComponent implements OnInit {
  checklistService = inject(ChecklistService);
  previewState = inject(PreviewStateService);
  checklistInstanceService = inject(ChecklistInstanceService);

  showChecklists = signal(false);
  checklists = this.checklistService.checklists;
  triggerVariant = input<'button' | 'card'>('button');
  triggerLabel = input('Lägg till checklista');

  async ngOnInit() {
    await this.checklistService.getChecklists();
  }

  async addChecklistToFolder(checklist: Checklist) {
    const currentFolderId = this.previewState.selectedFolderId();

    if (!currentFolderId) {
      return;
    }

    const instance: CreateChecklistInstanceRequest = {
      checklistId: checklist.id,
      folderId: currentFolderId,
    };

    await this.checklistInstanceService.createChecklistInstance(instance);
    this.showChecklists.set(false);
  }

  closeModal() {
    this.showChecklists.set(false);
  }
}
