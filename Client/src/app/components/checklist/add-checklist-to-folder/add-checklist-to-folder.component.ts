import { Component, inject, input, OnInit, signal } from '@angular/core';
import {ChecklistService} from '../../../services/checklist.service';
import {PreviewStateService} from '../../../services/preview-state.service';
import {Checklist} from '../../../models/checklist.models';
import {CreateChecklistInstanceRequest} from '../../../dtos/checklist-instance.dtos';
import {ChecklistInstanceService} from '../../../services/checklist-instance.service';
import { AddCardComponent } from '../../add-card/add-card.component';
import { Router } from '@angular/router';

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
  router = inject(Router);

  showChecklists = signal(false);
  checklists = this.checklistService.checklists;
  triggerVariant = input<'button' | 'card'>('button');
  triggerLabel = input('Lägg till checklista');
  errorMessage = signal('');
  isSubmitting = signal(false);

  async ngOnInit() {
    await this.checklistService.getChecklists();
  }

  async addChecklistToFolder(checklist: Checklist) {
    if (this.isSubmitting()) {
      return;
    }

    const currentFolderId = this.previewState.selectedFolderId();

    if (!currentFolderId) {
      this.errorMessage.set('Välj en mapp innan du lägger till en checklista.');
      return;
    }

    this.errorMessage.set('');
    this.isSubmitting.set(true);

    const instance: CreateChecklistInstanceRequest = {
      checklistId: checklist.id,
      folderId: currentFolderId,
    };

    try {
      await this.checklistInstanceService.createChecklistInstance(instance);
      this.closeModal();
    } catch (error) {
      console.error('Kunde inte länka checklistan till mappen', error);
      this.errorMessage.set('Kunde inte lägga till checklistan. Försök igen.');
    } finally {
      this.isSubmitting.set(false);
    }
  }

  async openCreateTemplate() {
    this.closeModal();
    await this.router.navigate(['/modify-checklist']);
  }

  closeModal() {
    this.showChecklists.set(false);
    this.errorMessage.set('');
  }
}
