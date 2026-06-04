import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'previewDate',
  standalone: true,
})
export class PreviewDatePipe implements PipeTransform {
  transform(value: Date | string | number | null | undefined): string {
    if (!value) {
      return '';
    }

    if (typeof value === 'number') {
      return this.formatRelative(new Date(value));
    }

    if (typeof value === 'string') {
      const hasTimezone = /[Zz]$/.test(value) || /[+-]\d{2}:\d{2}$/.test(value);
      const normalized = hasTimezone ? value : value + 'Z';
      const parsed = new Date(normalized);
      if (Number.isNaN(parsed.getTime())) {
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
      return this.formatTime(date);
    }

    if (daysAgo === 1) {
      return 'igår';
    }

    if (daysAgo <= 3) {
      return `${daysAgo} dagar sen`;
    }

    return this.formatCalendarDate(date);
  }

  private formatTime(date: Date): string {
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${hours}:${minutes}`;
  }

  private formatCalendarDate(date: Date): string {
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const year = date.getFullYear();
    return `${day}/${month} ${year}`;
  }
}

