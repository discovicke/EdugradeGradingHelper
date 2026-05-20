type IconType = 'folder' | 'file';
type FileExt = 'pdf' | 'png' | 'jpg' | 'log';

const ICON_BASE = '/assets/icons';

export const ICONS = {
  folder: {
    default: `${ICON_BASE}/folder.svg`,
  },
  file: {
    pdf: `${ICON_BASE}/text.svg`,
    jpg: `${ICON_BASE}/picture.svg`,
    png: `${ICON_BASE}/picture.svg`,
    log: `${ICON_BASE}/log.svg`,
    default: `${ICON_BASE}/file.svg`,
  },
} as const;

export function getIcon(type: IconType, extension?: string): string {
  if (type === 'folder') return ICONS.folder.default;
  if (!extension) return ICONS.file.default;

  const ext = extension.toLowerCase().replace('.', '') as FileExt;
  return ICONS.file[ext] ?? ICONS.file.default;
}
