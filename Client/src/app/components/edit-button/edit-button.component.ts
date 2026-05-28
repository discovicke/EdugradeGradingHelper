import { Component, inject, input, signal, HostListener, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { PreviewStateService } from '../../services/preview-state.service';
import { CardItem } from '../card/card.component';

@Component({
  selector: 'app-edit-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './edit-button.component.html',
  styleUrl: './edit-button.component.scss',
})
export class EditButtonComponent {
  private apiService = inject(ApiService);
  private previewState = inject(PreviewStateService);
  private elementRef = inject(ElementRef);

  // för 'item' (CardItem) så vi vet att det är cardItem vi ska redigera
  item = input.required<CardItem>();

