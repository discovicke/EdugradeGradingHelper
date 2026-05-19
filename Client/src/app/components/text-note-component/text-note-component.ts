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
  
}
