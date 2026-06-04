import {Component, computed, input} from '@angular/core';
import {ChecklistInstance} from '../../../models/checklist-instance-models';
import {CardItem} from '../../card/card.component';

@Component({
  selector: 'app-status-marker',
  imports: [],
  templateUrl: './status-marker.component.html',
  styleUrl: './status-marker.component.scss',
})
export class StatusMarkerComponent {

  checklistOrFolder = input<ChecklistInstance | CardItem>();

  isChecklistView = input(false);
  isFolderView = input(false);

  private folderItem = computed(() => this.checklistOrFolder() as CardItem | undefined);
  private checklist = computed(() => this.checklistOrFolder() as ChecklistInstance | undefined);

  // Folder beräkningar för status
  folderIsCompleted = computed(() => this.folderItem()?.isCompleted === true);
  folderHasNoChecklists = computed(() => this.folderItem()?.isCompleted === null);


  // Checklist beräkningar för status
  checklistIsCompleted = computed(() => this.checklist()?.isCompleted ?? false);
  checklistInfoText = computed(() => {
    const cl = this.checklist();
    if (!cl) return '';
    const completedItems = cl.itemInstances?.filter(i => i.isCompleted).length ?? 0;
    const totalItems = cl.itemInstances?.length ?? 0;
    if (totalItems === 0) return '';
    return `${completedItems}/${totalItems} punkter klara`;
  })

}
