import { Injectable, signal } from '@angular/core';

export type ToastType = 'success' | 'error' | 'info' | 'upload';

export interface Toast {
  id: string;
  message: string;
  type: ToastType;
  progress?: number; // 0-100, used for uploads
  fileName?: string;
  duration?: number; // ms, default for non-upload
}

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  toasts = signal<Toast[]>([]);

  show(message: string, type: ToastType = 'info', duration: number = 3000) {
    const id = Math.random().toString(36).substring(2, 9);
    const toast: Toast = { id, message, type, duration };
    
    this.toasts.update(t => [...t, toast]);

    if (type !== 'upload') {
      setTimeout(() => this.remove(id), duration);
    }
    
    return id;
  }

  success(message: string) {
    this.show(message, 'success');
  }

  error(message: string) {
    this.show(message, 'error', 5000);
  }

  // Upload queue methods
  startUpload(fileName: string): string {
    const id = Math.random().toString(36).substring(2, 9);
    const toast: Toast = { 
      id, 
      message: 'Laddar upp...', 
      type: 'upload', 
      fileName, 
      progress: 0 
    };
    this.toasts.update(t => [...t, toast]);
    return id;
  }

  updateUploadProgress(id: string, progress: number) {
    this.toasts.update(list => 
      list.map(t => t.id === id ? { ...t, progress } : t)
    );
  }

  finishUpload(id: string, success: boolean = true, customMessage?: string) {
    if (success) {
      this.toasts.update(list => 
        list.map(t => t.id === id ? { ...t, type: 'success', message: customMessage ?? 'Uppladdning klar!', progress: 100 } : t)
      );
      setTimeout(() => this.remove(id), 3000);
    } else {
      this.toasts.update(list => 
        list.map(t => t.id === id ? { ...t, type: 'error', message: customMessage ?? 'Uppladdning misslyckades' } : t)
      );
      setTimeout(() => this.remove(id), 5000);
    }
  }

  remove(id: string) {
    this.toasts.update(t => t.filter(toast => toast.id !== id));
  }
}
