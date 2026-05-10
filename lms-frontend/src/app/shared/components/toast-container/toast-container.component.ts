import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NotificationService } from '../../../features/notifications/services/notification.service';
import { ToastNotification } from '../../../features/notifications/models/notification.model';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './toast-container.component.html',
  styleUrl: './toast-container.component.scss'
})
export class ToastContainerComponent implements OnInit, OnDestroy {
  private readonly notificationService = inject(NotificationService);
  
  toasts: ToastNotification[] = [];
  private destroy$ = new Subject<void>();

  ngOnInit(): void {
    this.notificationService.toastNotifications$.subscribe(toast => {
      this.addToast(toast);
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private addToast(toast: ToastNotification): void {
    // Check if toast with same ID already exists
    if (this.toasts.find(t => t.id === toast.id)) {
      return;
    }

    this.toasts.push(toast);

    // Auto-remove toast after duration
    setTimeout(() => {
      this.removeToast(toast.id);
    }, toast.duration || 5000);
  }

  removeToast(toastId: string): void {
    const index = this.toasts.findIndex(t => t.id === toastId);
    if (index > -1) {
      this.toasts.splice(index, 1);
    }
  }

  getToastIcon(toast: ToastNotification): string {
    switch (toast.type) {
      case 'success':
        return '✅';
      case 'warning':
        return '⚠️';
      case 'error':
        return '❌';
      default:
        return 'ℹ️';
    }
  }

  getToastClass(toast: ToastNotification): string {
    return `toast toast-${toast.type}`;
  }

  closeToast(toastId: string): void {
    this.removeToast(toastId);
  }
}
