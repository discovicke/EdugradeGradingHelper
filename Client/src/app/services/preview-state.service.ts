import { Injectable, signal } from '@angular/core';
import { CardItem } from '../components/card/card.component';


@Injectable({
  providedIn: 'root',
})
export class PreviewStateService {

  showFolder = signal(true);

  folderView = signal(<CardItem[]>([]));

  timeLineView = signal('');
}
