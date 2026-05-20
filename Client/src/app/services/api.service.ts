import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface Folder {
  id: number;
  name: string;
  path: string;
}

@Injectable({
  providedIn: 'root',
})
export class ApiService {

  http = inject(HttpClient);

  async createFolder(folderName: string): Promise<Folder> {

    if (!folderName) {
      throw new Error('Folder name is required');
    }

    const folder = await firstValueFrom(
      this.http.post<Folder>(
        '/api/folder',
        { name: folderName }
      )
    );

    return folder;

    
  }


}
