import { Injectable, signal, computed } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class FolderStateService {

  private _currentFolderId = signal<number | null>(null);
  
  // komponenter kan läsa detta värde men inte ändra det av misstag.
  currentFolderId = this._currentFolderId.asReadonly();

  // En signal (Computed Signal)
  // Använda denna för att snabbt kolla om vi är i Root eller inte.
  isAtRoot = computed(() => this._currentFolderId() === null);

  // Kontrollerad uppdatering (Metod)
  // Det enda tillåtna sättet utifrån att ändra tillståndet. För att förhindra krockar.
  changeFolder(id: number | null): void {
    if (id !== null && id <= 0) {
      console.error('Försökte sätta ett ogiltigt mapp-ID:', id);
      return;
    }
    this._currentFolderId.set(id);
  }
  
}
