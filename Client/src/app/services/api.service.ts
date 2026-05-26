import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface Folder {
  id: number;
  name: string;
  createdAt: Date;
  path: string;
  parentId: number;
  children: Folder[];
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
        '/api/folders',
        { name: folderName }
      )
    );

    return folder;
  }

  async getRootFolders(): Promise<Folder[]> {

    const folders = await firstValueFrom(this.http.get<Folder[]>(
        '/api/folders',
      )
    );

    if (folders.length === 0) {
      return [];
    }

    return folders;
  }

}
