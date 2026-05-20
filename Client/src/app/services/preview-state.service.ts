import { Injectable, signal } from '@angular/core';


@Injectable({
  providedIn: 'root',
})
export class PreviewStateService {



  showFolder = signal(true);

  folderView = signal('');
  timeLineView = signal('');
}
