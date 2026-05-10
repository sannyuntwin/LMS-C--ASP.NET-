import { Injectable } from '@angular/core';
import { BehaviorSubject, distinctUntilChanged, map } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class LoadingService {
  private readonly activeRequests = new BehaviorSubject(0);
  readonly isLoading$ = this.activeRequests.pipe(
    map((count) => count > 0),
    distinctUntilChanged()
  );

  show(): void {
    this.activeRequests.next(this.activeRequests.value + 1);
  }

  hide(): void {
    const nextValue = Math.max(0, this.activeRequests.value - 1);
    this.activeRequests.next(nextValue);
  }
}
