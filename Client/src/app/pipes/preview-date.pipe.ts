import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'previewDate',
  standalone: true,
})
export class PreviewDatePipe implements PipeTransform {
  transform(value: Date | string | null | undefined): string {
    if (!value) {
      return '';
    }

    if (typeof value === 'string') {
      const parsed = new Date(value);
      if (Number.isNaN(parsed.getTime())) {
        // Behåller sedan tidigare formatterade etiketter som "IDAG 10:24", eller "IGÅR".
        // Keep already formatted labels like "IGÅR" untouched.
        return value;
      }
      return this.formatRelative(parsed);
    }

    return this.formatRelative(value);
  }

  private formatRelative(date: Date): string {
    const now = new Date();

    const startOfToday = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    const startOfDate = new Date(date.getFullYear(), date.getMonth(), date.getDate());

    const msPerDay = 24 * 60 * 60 * 1000;
    const daysAgo = Math.floor((startOfToday.getTime() - startOfDate.getTime()) / msPerDay);

    if (daysAgo <= 0) {
      return `IDAG ${this.formatTime(date)}`;
    }

    if (daysAgo === 1) {
      return 'IGÅR';
    }

    if (daysAgo <= 6) {
      return `${daysAgo} DAGAR SEN`;
    }

    return this.formatCalendarDate(date);
  }

  private formatTime(date: Date): string {
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${hours}:${minutes}`;
  }

  private formatCalendarDate(date: Date): string {
    return new Intl.DateTimeFormat('sv-SE', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
    }).format(date);
  }
}

