import {Component, computed, input} from '@angular/core';
import { getIcon, IMAGE_EXTENSIONS, TEXT_EXTENSIONS } from './icon.constants';
import { PreviewDatePipe } from '../../pipes/preview-date.pipe';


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
  imports: [PreviewDatePipe],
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

   isTextDocument = computed(() => {
    const ext = this.extension().toLowerCase();
    return TEXT_EXTENSIONS.includes(ext as any);
   });
   
   isImage = computed(() => {
    const ext = this.extension().toLowerCase();
    return IMAGE_EXTENSIONS.includes(ext as any)
   });

  title = computed(() => this.item().title);
  description = computed(() => this.item().description);
  fileSize = computed(() => this.item().fileSize);

  // fallback om attribut saknas
  extension = computed(() => this.item().extension ?? '-');
  createdAt = computed(() => this.item().createdAt ?? null);
}

