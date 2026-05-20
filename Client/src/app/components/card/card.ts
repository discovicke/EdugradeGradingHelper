import {Component, Input} from '@angular/core';

@Component({
  selector: 'app-card',
  imports: [ ],
  templateUrl: './card.html',
  styleUrl: './card.scss',
})
export class Card {
  @Input() item!: CardItem;



}

export type CardItemType = 'file' | 'folder';

export interface CardItem {
  title: string;
  description: string;
  createdAt?: Date | string; // bara relevant när type === 'file'
  type: CardItemType;
  extension?: string; // bara relevant när type === 'file'
}
