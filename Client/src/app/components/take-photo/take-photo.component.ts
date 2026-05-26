import { Component } from '@angular/core';

@Component({
  selector: 'app-take-photo',
  imports: [],
  templateUrl: './take-photo.component.html',
  styleUrl: './take-photo.component.scss',
})
export class TakePhotoComponent {

  onFileSelected(event: any) {
    console.log('Nu har vi valt en fil', event);
  }
}
