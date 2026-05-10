import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { NotificationService } from '../../../features/notifications/services/notification.service';
import { Notification } from '../../../features/notifications/models/notification.model';
import { ClickOutsideDirective } from '../../directives/click-outside.directive';

@Component({
  selector: 'app-notification-bell',
  standalone: true,
  imports: [CommonModule, RouterLink, ClickOutsideDirective],
  templateUrl: './notification-bell.component.html',
  styleUrl: './notification-bell.component.scss'
})
export class NotificationBellComponent {
  private readonly notificationService = inject(NotificationService);

  unreadCount = 0;
  notifications: Notification[] = [];
  isDropdownOpen = false;
  isLoading = false;

  constructor() {
    this.notificationService.unreadCount$.subscribe(count => {
      this.unreadCount = count;
    });

    this.notificationService.notifications$.subscribe(notifications => {
      this.notifications = notifications.slice(0, 5); // Show only 5 most recent
    });
  }

  toggleDropdown(): void {
    this.isDropdownOpen = !this.isDropdownOpen;
    
    if (this.isDropdownOpen) {
      this.loadNotifications();
    }
  }

  closeDropdown(): void {
    this.isDropdownOpen = false;
  }

  markAsRead(notificationId: string): void {
    this.notificationService.markAsRead(notificationId).subscribe();
  }

  markAllAsRead(): void {
    this.notificationService.markAllAsRead().subscribe();
  }

  viewAllNotifications(): void {
    this.closeDropdown();
    // Navigate to notifications page
  }

  private loadNotifications(): void {
    this.isLoading = true;
    this.notificationService.getNotifications(1, 5).subscribe(() => {
      this.isLoading = false;
    });
  }

  getNotificationIcon(notification: Notification): string {
    switch (notification.type) {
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

  getNotificationClass(notification: Notification): string {
    const baseClass = 'notification-item';
    const typeClass = `notification-${notification.type}`;
    const readClass = notification.isRead ? 'read' : 'unread';
    
    return `${baseClass} ${typeClass} ${readClass}`;
  }
}
