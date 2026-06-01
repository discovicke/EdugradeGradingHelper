type IconType = 'folder' | 'file' | 'checklist';

const ICON_BASE = '/assets/icons';

export const TEXT_EXTENSIONS = [
  'txt', 'md', 'rtf', 'doc', 'docx', 'odt', 'pdf', 'csv', 'json', 'xml', 'yaml', 'yml'
] as const;

export const IMAGE_EXTENSIONS = [
  'jpg', 'jpeg', 'png', 'gif', 'webp', 'bmp', 'svg', 'heic', 'tiff'
] as const;

const AUDIO_EXTENSIONS = [
  'mp3', 'wav', 'ogg', 'm4a', 'flac', 'aac'
] as const;

// Checklist-typer för senare (placeholder -> file.svg)
const CHECKLIST_EXTENSIONS = [
  'checklist', 'check', 'todo'
] as const;

// TODO: Ska vi stödja filmuppladdning så ska vi skapa en lista för det också och mappa

export const ICONS = {
  folder: {
    default: `${ICON_BASE}/folder.svg`,
  },
  file: {
    log: `${ICON_BASE}/log.svg`,
    text: `${ICON_BASE}/text.svg`,
    image: `${ICON_BASE}/picture.svg`,
    audio: `${ICON_BASE}/file.svg`,      // placeholder
    checklist: `${ICON_BASE}/file.svg`,  // placeholder
    default: `${ICON_BASE}/file.svg`,
  },
  checklist: {
    default: `${ICON_BASE}/checklist.svg`,
  }
} as const;

const EXTENSION_TO_ICON: Record<string, string> = {
  ...Object.fromEntries(TEXT_EXTENSIONS.map((ext) => [ext, ICONS.file.text])),
  ...Object.fromEntries(IMAGE_EXTENSIONS.map((ext) => [ext, ICONS.file.image])),
  ...Object.fromEntries(AUDIO_EXTENSIONS.map((ext) => [ext, ICONS.file.audio])),
  ...Object.fromEntries(CHECKLIST_EXTENSIONS.map((ext) => [ext, ICONS.file.checklist])),
};

function normalizeExtension(extension?: string): string {
  return (extension ?? '').trim().toLowerCase().replace(/^\./, '');
}

export function getIcon(type: IconType, extension?: string): string {
  if (type === 'folder') {
    return ICONS.folder.default;
  }

  if (type === 'checklist') {
    return ICONS.checklist.default;
  }

  const ext = normalizeExtension(extension);
  if (!ext) {
    return ICONS.file.default;
  }

  if (ext === '.log') {
    return ICONS.file.log;
  }
  if(IMAGE_EXTENSIONS.includes(ext as any) ){
    return ICONS.file.image;
  }
  if (TEXT_EXTENSIONS.includes(ext as any)){
    return ICONS.file.text;
  }

  return EXTENSION_TO_ICON[ext] ?? ICONS.file.default;
}
