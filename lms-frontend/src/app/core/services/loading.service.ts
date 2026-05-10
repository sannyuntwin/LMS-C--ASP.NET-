import { Injectable } from '@angular/core';
import { BehaviorSubject, distinctUntilChanged, map, debounceTime } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class LoadingService {
  private readonly activeRequests = new BehaviorSubject(0);
  readonly isLoading$ = this.activeRequests.pipe(
    debounceTime(0),
    map((count) => count > 0),
    distinctUntilChanged()
  );

  show(): void {
    const currentValue = this.activeRequests.value;
    this.activeRequests.next(currentValue + 1);
  }

  hide(): void {
    const currentValue = this.activeRequests.value;
    if (currentValue > 0) {
      this.activeRequests.next(currentValue - 1);
    }
  }
}
