import {Component, computed, input} from '@angular/core';

export type CardItemType = 'file' | 'folder';

export interface CardItem {
  title: string;
  description?: string;
  createdAt?: Date | string; // bara relevant när type === 'file'
  type: CardItemType;
  extension?: string; // bara relevant när type === 'file'
}

@Component({
  selector: 'app-card',
  imports: [ ],
  templateUrl: './card.html',
  styleUrl: './card.scss',
})
export class Card {
  item = input.required<CardItem>();

  isFolder = computed(() => this.item().type === 'folder');
  isFile = computed(() => this.item().type === 'file');

  title = computed(() => this.item().title);
  description = computed(() => this.item().description);

  // fallback om attribut saknas
  extension = computed(() => this.item().extension ?? '-');
  createdAt = computed(() => this.item().createdAt ?? null);
}

