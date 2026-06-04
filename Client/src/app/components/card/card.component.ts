import { AfterViewInit, Component, ElementRef, OnDestroy, computed, inject, input, signal } from '@angular/core';
import { IMAGE_EXTENSIONS, TEXT_EXTENSIONS } from './icon.constants';
import { PreviewDatePipe } from '../../pipes/preview-date.pipe';
import { EditButtonComponent } from '../edit-button/edit-button.component';
import { LucideFile, LucideFileImage, LucideFileText, LucideFolder, LucideListChecks, LucideMessageSquare } from '@lucide/angular';
import { ChecklistInstance } from '../../models/checklist-instance-models';
import { StatusMarkerComponent } from '../checklist/status-marker/status-marker.component';


export type CardItemType = 'file' | 'folder' | 'checklist';

export interface CardItem {
  id?: number;
  parentId?: number | null;
  title: string;
  description?: string;
  fileSize?: string;
  createdAt?: Date | string;
  type: CardItemType;
  extension?: string;
  checklistInstance?: ChecklistInstance;
  isCompleted?: boolean | null;
  completedChecklistCount?: number;
  totalChecklistCount?: number;
}

@Component({
  selector: 'app-card',
  imports: [PreviewDatePipe, EditButtonComponent, StatusMarkerComponent, LucideFile, LucideFileImage, LucideFileText, LucideFolder, LucideListChecks, LucideMessageSquare],
  templateUrl: './card.component.html',
  styleUrl: './card.component.scss',
})
export class Card implements AfterViewInit, OnDestroy {
  private readonly elementRef = inject(ElementRef<HTMLElement>);
  private readonly cardWidth = signal(Number.POSITIVE_INFINITY);
  private resizeObserver?: ResizeObserver;

  item = input.required<CardItem>();

  isFolder = computed(() => this.item().type === 'folder');
  isFile = computed(() => this.item().type === 'file');
  isChecklist = computed(() => this.item().type === 'checklist');

   isTextDocument = computed(() => {
    const ext = this.extension().toLowerCase();
    return TEXT_EXTENSIONS.includes(ext as any);
   });

   isImage = computed(() => {
    const ext = this.extension().toLowerCase();
    return IMAGE_EXTENSIONS.includes(ext as any)
   });

  title = computed(() => this.item().title);
  logDisplayTitle = computed(() => this.getLogDisplayTitle(this.title(), this.extension()));
  description = computed(() => this.item().description);
  checklistInstance = computed(() => this.item().checklistInstance);
  isCompleted = computed(() => this.item().isCompleted);
  completedChecklistCount = computed(() => this.item().completedChecklistCount);
  totalChecklistCount = computed(() => this.item().totalChecklistCount);
  fileSize = computed(() => this.item().fileSize);

  // fallback om attribut saknas
  extension = computed(() => this.item().extension ?? '-');
  createdAt = computed(() => this.item().createdAt ?? null);
  fileTitleParts = computed(() => this.getFileTitleParts(this.title(), this.getAdaptiveMaxLength()));

  ngAfterViewInit() {
    if (typeof ResizeObserver === 'undefined') {
      return;
    }

    this.resizeObserver = new ResizeObserver((entries) => {
      const width = entries[0]?.contentRect.width;
      if (typeof width === 'number' && width > 0) {
        this.cardWidth.set(width);
      }
    });

    this.resizeObserver.observe(this.elementRef.nativeElement);
  }

  ngOnDestroy() {
    this.resizeObserver?.disconnect();
  }

  private getAdaptiveMaxLength() {
    const width = this.cardWidth();

    // Wide cards (typically desktop) keep full filenames.
    if (width >= 560) {
      return Number.MAX_SAFE_INTEGER;
    }

    if (width >= 170) {
      return Number.MAX_SAFE_INTEGER;
    }

    const estimatedAvailableTextWidth = Math.max(120, width - 170);
    const estimatedCharacters = Math.floor(estimatedAvailableTextWidth / 8.6);
    return Math.max(18, Math.min(44, estimatedCharacters));
  }

  private getFileTitleParts(value: string, maxLength: number) {
    if (value.length <= maxLength) {
      return {
        start: value,
        end: '',
        isTruncated: false,
      };
    }

    const dotIndex = value.lastIndexOf('.');
    const hasExtension = dotIndex > 0 && dotIndex < value.length - 1;
    const tailLength = hasExtension ? 12 : 10;
    const headLength = Math.max(10, maxLength - tailLength - 1);

    return {
      start: value.slice(0, headLength),
      end: value.slice(-tailLength),
      isTruncated: true,
    };
  }

  private getLogDisplayTitle(value: string, extension: string) {
    if (extension.toLowerCase() !== 'log') {
      return value;
    }

    return value.replace(/\.log$/i, '');
  }
}

