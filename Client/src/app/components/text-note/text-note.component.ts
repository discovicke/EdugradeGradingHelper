import { Component, inject, input } from '@angular/core';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { PreviewStateService } from '../../services/preview-state.service';


interface FolderNote {
  Title:string;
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
    CommonModule
  ],
  templateUrl: './text-note.component.html',
  styleUrl: './text-note.component.scss',
})
export class TextNoteComponent {

  // Håller reda på vilket mapp-ID användaren befinner sig i just nu
  currentFolderId: string = 'root';
  previewState = inject(PreviewStateService);


  currentNote: string = '';

  fastcomment: string = "Snabbkommentar";


  allNotes: FolderNote[] = [];



  id = input<string>('root');

  get filteredNotes() {
    return this.allNotes.filter(note => note.folderId === this.id());
  }


  saveNote(): void {
    if (this.currentNote.trim()) {
      const noteText = this.currentNote.trim();

      // Sparar ner innehållet tillsammans med nuvarande mapp, tidsstämpel och titel
      this.allNotes.push({
        folderId: this.id(),
        text: noteText,
        createdAt: new Date(),
        Title: this.fastcomment
      });

      // Visar noten i fil-listan som en snabbkommentar (.log)
      this.previewState.addQuickLogFile(noteText);

      // Tömmer input-fältet. Detta gör att det "nya" fältet renderas tomt direkt.
      this.currentNote = '';
    }
  }
}
