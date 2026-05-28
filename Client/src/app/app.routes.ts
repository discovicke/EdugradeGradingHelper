import { Routes } from '@angular/router';
import { MainViewComponent } from './components/main-view/main-view.component';
import {ChecklistsComponent} from './components/checklist/checklists/checklists.component';
import {ModifyChecklistComponent} from './components/checklist/modify-checklist/modify-checklist.component';
import {ChecklistViewComponent} from './components/checklist/checklist-view/checklist-view.component';

export const routes: Routes = [
  {
    path: '',
    component: MainViewComponent
  },
  {
    path: 'folders/:folderId',
    component: MainViewComponent
  },
  {
      path: 'checklists',
      component: ChecklistsComponent
  },
  {
      path: 'modify-checklist',
      component: ModifyChecklistComponent
  },
  {
      path: 'checklist-view/:instanceId',
      component: ChecklistViewComponent
  }
];
