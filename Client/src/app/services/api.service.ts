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

export interface ServerFile {
  id: number;
  name: string;
  createdAt: string;
  parentId: number | null;
}

export interface UploadFileResponse {
  id: number;
  createdAt: string;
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

  async getAllFiles(): Promise<ServerFile[]> {
    return firstValueFrom(this.http.get<ServerFile[]>('/api/files'));
  }

  async uploadFile(file: File, parentId: number | null = null): Promise<UploadFileResponse> {
    if (!file) {
      throw new Error('File is required');
    }

    const formData = new FormData();
    formData.append('name', file.name);
    if (parentId !== null) {
      formData.append('parentId', String(parentId));
    }
    formData.append('fileData', file, file.name);

    return firstValueFrom(this.http.post<UploadFileResponse>('/api/files', formData));
  }

}
