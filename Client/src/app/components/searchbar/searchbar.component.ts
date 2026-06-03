import { Component, OnDestroy, output } from '@angular/core';
import { LucideSearch } from '@lucide/angular';

import { Subject, Subscription, debounceTime, distinctUntilChanged } from 'rxjs';

@Component({

  selector: 'app-searchbar',

  imports: [LucideSearch],

  templateUrl: './searchbar.component.html',

  styleUrl: './searchbar.component.scss',

})

export class SearchbarComponent implements OnDestroy {

  readonly searchChange = output<string>();

  private searchSubject = new Subject<string>();

  private sub: Subscription;

  constructor() {

    this.sub = this.searchSubject.pipe(

      debounceTime(250),

      distinctUntilChanged()

    ).subscribe(query => {

      this.searchChange.emit(query.trim());

    });

  }

  onInput(event: Event) {

    const value = (event.target as HTMLInputElement).value;

    this.searchSubject.next(value);

  }

  ngOnDestroy() {

    this.sub.unsubscribe();

  }

}
