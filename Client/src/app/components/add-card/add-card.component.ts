import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-add-card',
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

