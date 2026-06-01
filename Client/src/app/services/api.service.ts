import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';


export interface Folder {
  id: number;
  name: string;
  createdAt: string;
  parentId: number | null;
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

  async createFolder(folderName: string, parentId: number | null = null): Promise<Folder> {

    if (!folderName) {
      throw new Error('Folder name is required');
    }

    const folder = await firstValueFrom(
      this.http.post<Folder>(
        '/api/folders',
        { name: folderName, parentId }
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

  async getFileContent(fileId: number): Promise<Blob> {
    if (!Number.isInteger(fileId) || fileId <= 0) {
      throw new Error('Valid file id is required');
    }

    return firstValueFrom(
      this.http.get(`/api/files/${fileId}/content`, {
        responseType: 'blob',
      })
    );
  }

  async getFolderChildren(folderId: number): Promise<Folder[]> {
    return firstValueFrom(this.http.get<Folder[]>(`/api/folders/${folderId}/children`));
  }

  async getSiblingFolders(folderId: number): Promise<Folder[]> {
    return firstValueFrom(this.http.get<Folder[]>(`/api/folders/${folderId}/siblings`));
  }

  async getFolderById(folderId: number): Promise<Folder> {
    return firstValueFrom(this.http.get<Folder>(`/api/folders/${folderId}`));
  }

  async getFilesByFolder(folderId: number): Promise<ServerFile[]> {
    return firstValueFrom(this.http.get<ServerFile[]>(`/api/files/by-folder/${folderId}`));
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

  async deleteFile(id: number): Promise<void> {
    await firstValueFrom(
      this.http.delete(`/api/files/${id}`)
    );
  }
  async deleteFolder(id: number): Promise<void> {
    await firstValueFrom(
      this.http.delete(`/api/folders/${id}`)
    );
  }
  async updateFileName(id: number, newName: string): Promise<any> {
    return await firstValueFrom(
      this.http.put(`/api/files/${id}`, {
        id: id,
        name: newName
      })
    );
  }
  async updateFolderName(id: number, newName: string): Promise<any> {
    return await firstValueFrom(
      this.http.put(`/api/folders/${id}`, {
        name: newName
      })
    );
  }

  async getFolderChainWithFiles(folderId: number): Promise<{ folder: Folder; files: ServerFile[]; subFolders: Folder[] }[]> {
    //Bygg stack från root till nuvarande mapp
    const stack: Folder[] = [];
    let currentId: number | null = folderId;
    let safetyCounter = 0; // För att undvika oändliga loopar
    while (currentId !== null && safetyCounter < 50) {
      const folder = await this.getFolderById(currentId);
      stack.push(folder);
      currentId = folder.parentId;
      safetyCounter++;
    }
    stack.reverse(); // Nu har vi stacken från root till nuvarande mapp

    const chain = await Promise.all(

      stack.map(async (folder) => ({
        folder,
        files: await this.getFilesByFolder(folder.id),
        subFolders: await this.getFolderChildren(folder.id)
      }))
    );
    return chain;
  }

}
