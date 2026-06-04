import { Component, inject, input, output, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideFolder, LucideChevronRight, LucideChevronDown, LucideX } from '@lucide/angular';
import { CardItem } from '../../card/card.component';
import { ApiService } from '../../../services/api.service';

interface FolderFlat {
  id: number;
  name: string;
  parentId: number | null;
}

interface TreeNode {
  id: number;
  name: string;
  parentId: number | null;
  children: TreeNode[];
}

interface FlatNode {
  id: number | null;
  name: string;
  level: number;
  hasChildren: boolean;
  isExpanded: boolean;
  isSelected: boolean;
  isDisabled: boolean;
}

@Component({
  selector: 'app-move-modal',
  standalone: true,
  imports: [CommonModule, LucideFolder, LucideChevronRight, LucideChevronDown, LucideX],
  templateUrl: './move-modal.component.html',
  styleUrl: './move-modal.component.scss',
})
export class MoveModalComponent implements OnInit {
  private apiService = inject(ApiService);

  item = input.required<CardItem>();

  confirm = output<number | null>();
  cancel = output<void>();

  isLoading = signal(true);
  error = signal<string | null>(null);

  private treeNodes: TreeNode[] = [];
  expandedIds = signal<Set<number>>(new Set());
  selectedId = signal<number | null>(null);
  excludedIds = signal<Set<number>>(new Set());

  ngOnInit() {
    this.loadFolders();
  }

  private async loadFolders() {
    try {
      this.isLoading.set(true);
      this.error.set(null);

      const raw = await this.apiService.getSearchScopeFolders(null);
      const allFolders: FolderFlat[] = raw.map(f => ({
        id: f.id,
        name: f.name,
        parentId: f.parentId,
      }));
      const item = this.item();

      const excluded = new Set<number>();
      if (item.type === 'folder' && item.id) {
        const desc = this.findDescendants(item.id, allFolders);
        desc.forEach(d => excluded.add(d));
      }
      this.excludedIds.set(excluded);

      this.treeNodes = this.buildTree(allFolders);

      const toExpand = this.findAncestors(item.parentId ?? undefined, allFolders);
      this.expandedIds.set(new Set(toExpand));

      this.selectedId.set(item.parentId ?? null);

      this.isLoading.set(false);
    } catch {
      this.error.set('Kunde inte ladda mappstrukturen.');
      this.isLoading.set(false);
    }
  }

  private findDescendants(folderId: number, folders: FolderFlat[]): number[] {
    const map = new Map<number | null, number[]>();
    for (const f of folders) {
      const key = f.parentId;
      if (!map.has(key)) map.set(key, []);
      map.get(key)!.push(f.id);
    }

    const result: number[] = [folderId];
    const queue = [folderId];
    while (queue.length > 0) {
      const id = queue.shift()!;
      const children = map.get(id) ?? [];
      for (const childId of children) {
        if (!result.includes(childId)) {
          result.push(childId);
          queue.push(childId);
        }
      }
    }
    return result;
  }

  private findAncestors(childId: number | undefined, folders: FolderFlat[]): number[] {
    if (!childId) return [];
    const map = new Map<number, number | null>();
    for (const f of folders) {
      map.set(f.id, f.parentId);
    }

    const ancestors: number[] = [];
    let current: number | null | undefined = childId;
    while (current != null) {
      const parent = map.get(current);
      if (parent != null) {
        ancestors.push(parent);
      }
      current = parent;
    }
    return ancestors;
  }

  private buildTree(folders: FolderFlat[]): TreeNode[] {
    const map = new Map<number | null, FolderFlat[]>();
    for (const f of folders) {
      const key = f.parentId;
      if (!map.has(key)) map.set(key, []);
      map.get(key)!.push(f);
    }

    const build = (parentKey: number | null): TreeNode[] => {
      return (map.get(parentKey) ?? [])
        .map(f => ({
          id: f.id,
          name: f.name,
          parentId: f.parentId,
          children: build(f.id),
        }));
    };

    return build(null);
  }

  get visibleNodes(): FlatNode[] {
    const excluded = this.excludedIds();
    const expanded = this.expandedIds();
    const selected = this.selectedId();

    const flatten = (nodes: TreeNode[], level: number): FlatNode[] => {
      const result: FlatNode[] = [];
      for (const node of nodes) {
        const isDisabled = excluded.has(node.id);
        const isExpanded = !isDisabled && expanded.has(node.id);
        const hasChildren = node.children.length > 0;

        result.push({
          id: node.id,
          name: node.name,
          level,
          hasChildren,
          isExpanded,
          isSelected: node.id === selected,
          isDisabled,
        });

        if (isExpanded && hasChildren) {
          result.push(...flatten(node.children, level + 1));
        }
      }
      return result;
    };

    return flatten(this.treeNodes, 0);
  }

  toggleExpand(id: number) {
    this.expandedIds.update(set => {
      const next = new Set(set);
      if (next.has(id)) {
        next.delete(id);
      } else {
        next.add(id);
      }
      return next;
    });
  }

  selectFolder(id: number | null) {
    if (id != null && this.excludedIds().has(id)) return;
    this.selectedId.set(id);
  }

  isCurrentParent(): boolean {
    return this.selectedId() === (this.item().parentId ?? null);
  }

  confirmMove() {
    this.confirm.emit(this.selectedId());
  }

  cancelMove() {
    this.cancel.emit();
  }
}
