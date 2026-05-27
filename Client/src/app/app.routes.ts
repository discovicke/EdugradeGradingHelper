import { Routes } from '@angular/router';
import { MainViewComponent } from './components/main-view/main-view.component';

export const routes: Routes = [
  {
    path: '',
    component: MainViewComponent
  },
  {
    path: 'folders/:folderId',
    component: MainViewComponent
  }
];
