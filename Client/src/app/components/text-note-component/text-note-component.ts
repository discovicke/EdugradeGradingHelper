import { Component, input } from '@angular/core';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';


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
  templateUrl: './text-note-component.html',
  styleUrl: './text-note-component.scss',
})
export class TextNoteComponent {
  
  // Håller reda på vilket mapp-ID användaren befinner sig i just nu
  currentFolderId: string = 'root';

  
  currentNote: string = '';

  fastcomment: string = "Snabbkommentar";

  
  allNotes: FolderNote[] = [];

  // Injicera routern för att automatiskt känna av adressfältet 
  constructor(private route: ActivatedRoute) {}

  id = input<string>('root');

  get filteredNotes() {
    return this.allNotes.filter(note => note.folderId === this.id());
  }


  saveNote(): void {
    if (this.currentNote.trim()) {
      // Sparar ner innehållet tillsammans med nuvarande mapp, tidsstämpel och titel
      this.allNotes.push({
        folderId: this.currentFolderId,
        text: this.currentNote,
        createdAt: new Date(),
        Title: this.fastcomment
      });

      // Tömmer input-fältet. Detta gör att det "nya" fältet renderas tomt direkt.
      this.currentNote = '';
    }
  }
}