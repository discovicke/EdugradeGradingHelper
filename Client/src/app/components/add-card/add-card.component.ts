import { Component, input, output } from '@angular/core';
import { LucidePlus } from '@lucide/angular';

@Component({
  selector: 'app-add-card',
  imports: [LucidePlus],
  templateUrl: './add-card.component.html',
  styleUrl: './add-card.component.scss',
})
export class AddCardComponent {
  label = input.required<string>();
  readonly addClicked = output<void>();

  onClick() {
    this.addClicked.emit();
  }
}

