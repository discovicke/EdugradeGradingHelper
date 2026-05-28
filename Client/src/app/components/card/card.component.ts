import {Component, computed, input} from '@angular/core';
import { getIcon } from './icon.constants';
import { PreviewDatePipe } from '../../pipes/preview-date.pipe';
import { EditButtonComponent } from '../edit-button/edit-button.component';


export type CardItemType = 'file' | 'folder';

export interface CardItem {
  id?: number;
  parentId?: number | null;
  title: string;
  description?: string;
  fileSize?: string;
  createdAt?: Date | string; // bara relevant när type === 'file'
  type: CardItemType;
  extension?: string; // bara relevant när type === 'file'
}

@Component({
  selector: 'app-card',
  imports: [PreviewDatePipe,EditButtonComponent],
  templateUrl: './card.component.html',
  styleUrl: './card.component.scss',
})
export class Card {
  item = input.required<CardItem>();
  icon = computed(() =>
    getIcon(this.item().type, this.item().extension)
  );

  isFolder = computed(() => this.item().type === 'folder');
  isFile = computed(() => this.item().type === 'file');

  title = computed(() => this.item().title);
  description = computed(() => this.item().description);
  fileSize = computed(() => this.item().fileSize);

  // fallback om attribut saknas
  extension = computed(() => this.item().extension ?? '-');
  createdAt = computed(() => this.item().createdAt ?? null);
}

