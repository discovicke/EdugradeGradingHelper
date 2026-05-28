import {Component, inject, signal} from '@angular/core';
import { ChecklistService} from '../../../services/checklist.service';
import {FolderStateService} from '../../../services/folder-state.service';
import {Checklist} from '../../../models/checklist.models';
import {Router} from '@angular/router';
import {CreateChecklistInstanceRequest} from '../../../dtos/checklist-instance.dtos';
import {ChecklistInstanceService} from '../../../services/checklist-instance.service';


@Component({
  selector: 'app-add-checklist-to-folder',
  imports: [],
  templateUrl: './add-checklist-to-folder.component.html',
  styleUrl: './add-checklist-to-folder.component.scss',
})
export class AddChecklistToFolderComponent {
  checklistService = inject(ChecklistService);
  folderService = inject(FolderStateService);
  checklistInstanceService = inject(ChecklistInstanceService);
  router = inject(Router);

  showChecklists = signal(false);
  checklists = this.checklistService.checklists;

  async addChecklistToFolder(checklist: Checklist) {
    const currentFolderId = this.folderService.currentFolderId();

    if (!currentFolderId) {
      return;
    }

    const instance: CreateChecklistInstanceRequest = {
      checklistId: checklist.id,
      folderId: currentFolderId
    }

    await this.checklistInstanceService.createChecklistInstance(instance);
    this.showChecklists = signal(false);
  }
}
