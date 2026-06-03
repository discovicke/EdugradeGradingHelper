import { Component, inject, input } from '@angular/core';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { PreviewStateService } from '../../services/preview-state.service';
import { ApiService } from '../../services/api.service';
import { ConflictEnum } from '../../models/conflict-enum.models';
import { LucideSendHorizontal } from '@lucide/angular';


export interface FolderNote {
  Title: string;
  folderId: string;
  text: string;
  createdAt: Date;
}



@Component({
  selector: 'app-text-note-component',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    FormsModule,
    CommonModule,
    LucideSendHorizontal,
  ],
  templateUrl: './text-note.component.html',
  styleUrl: './text-note.component.scss',
})
export class TextNoteComponent {

  // Håller reda på vilket mapp-ID användaren befinner sig i just nu
  currentFolderId: string = 'root';
  previewState = inject(PreviewStateService);
  apiService = inject(ApiService);

  currentNote: string = '';


  id = input<string>('root');

  allNotes: FolderNote[] = [];

  get filteredNotes() {
    return this.allNotes.filter(note => note.folderId === this.id());
  }

  async saveNote(): Promise<void> {
    if (!this.currentNote.trim()) return;

    const name = this.currentNote.trim();
    const parentId = this.previewState.selectedFolderId();

    const blob = new Blob([name], { type: 'text/plain' });
    const file = new File([blob], `${name}.log`, { type: 'text/plain' });

    const response = await this.apiService.uploadFile(file, parentId, ConflictEnum.AutoRename);

    const displayName = (response.name ?? this.currentNote.trim()).replace('.log', '');
    this.previewState.addQuickLogFile(displayName);
    this.currentNote = '';
  }
}
