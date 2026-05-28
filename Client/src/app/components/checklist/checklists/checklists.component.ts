import { Component, inject, OnInit } from '@angular/core';
import { ChecklistService } from '../../../services/checklist.service';
import { Router } from '@angular/router';
import type { Checklist } from '../../../models/checklist.models';


@Component({
  selector: 'app-checklists',
  imports: [],
  templateUrl: './checklists.component.html',
  styleUrl: './checklists.component.scss',
})
export class ChecklistsComponent implements OnInit {

  async ngOnInit() {
    await this.service.getChecklists();
  }

  service = inject(ChecklistService);
  router = inject(Router);

  checklists = this.service.checklists;

  onCreateChecklist() {
    this.router.navigate(['/modify-checklist']);
  }

  async onDeleteChecklist(checklist: Checklist) {
    if (!checklist) return;
    await this.service.deleteChecklist(checklist.id);
  }

  async onEditChecklist(checklist: Checklist) {
    if (!checklist) {
      return;
    }
    this.service.currentChecklist.set(checklist);
    await this.router.navigate(['/modify-checklist']);
  }
}
