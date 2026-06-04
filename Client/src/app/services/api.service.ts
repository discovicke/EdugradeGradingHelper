import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpEvent, HttpEventType, HttpResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ChecklistInstance } from '../models/checklist-instance-models';
import { ConflictEnum } from '../models/conflict-enum.models';
import { ConflictRequest } from '../dtos/conflict.dtos';


export interface Folder {
  id: number;
  name: string;
  createdAt: string;
  parentId: number | null;
  children: Folder[];
  isCompleted: boolean | null;
  completedChecklistCount: number;
  totalChecklistCount: number;
  checklists?: ChecklistInstance[];
}

export interface ServerFile {
  id: number;
  name: string;
  createdAt: string;
  parentId: number | null;
  parentName: string | null;
}

export interface UploadFileResponse {
  id: number;
  name?: string;
  createdAt: string;
}

@Injectable({
  providedIn: 'root',
})
export class ApiService {

  http = inject(HttpClient);

  async getSearchScopeFolders(folderId: number | null): Promise<Folder[]> {
    const params = folderId ? `?folderId=${folderId}` : '';
    const folders = await firstValueFrom(
      this.http.get<Folder[]>(`/api/folders/search-scope${params}`)
    );
    return folders;
  }

  async getSearchScopeFiles(folderId: number | null): Promise<ServerFile[]> {
    const params = folderId ? `?folderId=${folderId}` : '';
    const files = await firstValueFrom(
      this.http.get<ServerFile[]>(`/api/files/search-scope${params}`)
    );
    return files;
  }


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

  async downloadFolderArchive(
    folderId: number,
    onProgress?: (progress: number | null) => void,
  ): Promise<HttpResponse<Blob>> {
    if (!Number.isInteger(folderId) || folderId <= 0) {
      throw new Error('Valid folder id is required');
    }

    return new Promise<HttpResponse<Blob>>((resolve, reject) => {
      this.http
        .get(`/api/folders/${folderId}/archive`, {
          observe: 'events',
          reportProgress: true,
          responseType: 'blob',
        })
        .subscribe({
          next: (event: HttpEvent<Blob>) => {
            if (event.type === HttpEventType.DownloadProgress) {
              if (event.total && event.total > 0) {
                const progress = Math.round((event.loaded / event.total) * 100);
                onProgress?.(Math.min(100, Math.max(0, progress)));
              } else {
                onProgress?.(null);
              }
            }

            if (event.type === HttpEventType.Response) {
              onProgress?.(100);
              resolve(event);
            }
          },
          error: reject,
        });
    });
  }

  async downloadRootArchive(
    onProgress?: (progress: number | null) => void,
  ): Promise<HttpResponse<Blob>> {
    return new Promise<HttpResponse<Blob>>((resolve, reject) => {
      this.http
        .get('/api/folders/root/archive', {
          observe: 'events',
          reportProgress: true,
          responseType: 'blob',
        })
        .subscribe({
          next: (event: HttpEvent<Blob>) => {
            if (event.type === HttpEventType.DownloadProgress) {
              if (event.total && event.total > 0) {
                const progress = Math.round((event.loaded / event.total) * 100);
                onProgress?.(Math.min(100, Math.max(0, progress)));
              } else {
                onProgress?.(null);
              }
            }

            if (event.type === HttpEventType.Response) {
              onProgress?.(100);
              resolve(event);
            }
          },
          error: reject,
        });
    });
  }

  async uploadFile(file: File, parentId: number | null = null, conflictResolution?: ConflictEnum, onProgress?: (progress: number) => void): Promise<UploadFileResponse> {
    if (!file) {
      throw new Error('File is required');
    }

    const formData = new FormData();
    formData.append('name', file.name);
    if (parentId !== null) {
      formData.append('parentId', String(parentId));
    }
    if (conflictResolution !== undefined) {
      formData.append('conflictResolution', String(conflictResolution));
    }
    formData.append('fileData', file, file.name);

    return new Promise<UploadFileResponse>((resolve, reject) => {
      this.http
        .post<UploadFileResponse>('/api/files', formData, {
          reportProgress: true,
          observe: 'events',
        })
        .subscribe({
          next: (event: HttpEvent<UploadFileResponse>) => {
            if (event.type === HttpEventType.UploadProgress) {
              if (event.total && event.total > 0) {
                const progress = Math.round((event.loaded / event.total) * 100);
                onProgress?.(progress);
              }
            } else if (event.type === HttpEventType.Response) {
              if (event.body) {
                onProgress?.(100);
                resolve(event.body);
              } else {
                reject(new Error('Inget svar från servern.'));
              }
            }
          },
          error: (err) => {
            reject(err);
          },
        });
    });
  }

  async overwriteFile(file: File, conflictRequest: ConflictRequest): Promise<UploadFileResponse> {
    if (!file) {
      throw new Error('File is required');
    }

    const formData = new FormData();
    formData.append('id', String(conflictRequest.id));
    formData.append('name', conflictRequest.name);
    formData.append('parentId', String(conflictRequest.parentId));
    formData.append('conflictEnum', String(conflictRequest.conflictEnum));
    formData.append('fileData', file, file.name);

    return firstValueFrom(this.http.put<UploadFileResponse>(`/api/files/${conflictRequest.id}`, formData));
  }

 async deleteFile(id: number): Promise<void>{
  await firstValueFrom(
    this.http.delete(`/api/files/${id}`)
  );
 }
 async deleteFolder(id:number): Promise<void>{
  await firstValueFrom(
    this.http.delete(`/api/folders/${id}`)
  );
 }
async updateFileName(id: number, newName: string, parentId: number | null): Promise<any>{
  return await firstValueFrom(
    this.http.put(`/api/files/${id}`, {
      id: id,
      name: newName,
      parentId: parentId,
    })
  );
}
async updateFolderName(id: number, newName: string, parentId: number | null): Promise<any>{
  return await firstValueFrom(
    this.http.put(`/api/folders/${id}`, {
      name: newName,
      parentId: parentId,
    })
  );
}

async moveFolder(id: number, newParentId: number | null, folderName: string): Promise<any> {
  return firstValueFrom(
    this.http.put(`/api/folders/${id}`, {
      name: folderName,
      parentId: newParentId,
    })
  );
}

async moveFile(id: number, newParentId: number | null, fileName: string): Promise<any> {
  return firstValueFrom(
    this.http.put(`/api/files/${id}`, {
      id: id,
      name: fileName,
      parentId: newParentId,
      conflictResolution: ConflictEnum.AutoRename
    })
  );
}

  async getRelevantFilesForFolder(folderId: number): Promise<ServerFile[]> {
    return firstValueFrom(this.http.get<ServerFile[]>(`/api/folders/${folderId}/view`));
  }

}
