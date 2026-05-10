import { Injectable, inject, OnDestroy } from '@angular/core';
import { catchError, map, Observable, BehaviorSubject, timer, Subject, of } from 'rxjs';
import { switchMap, tap, repeat, takeUntil, filter } from 'rxjs/operators';
import { Notification, NotificationSummary, ToastNotification } from '../models/notification.model';
import { ApiService } from '../../../core/services/api.service';

@Injectable({
  providedIn: 'root'
})
export class NotificationService implements OnDestroy {
  private readonly apiService = inject(ApiService);
  private readonly TOKEN_KEY = 'lms_token';
  
  private notificationsSubject = new BehaviorSubject<Notification[]>([]);
  private unreadCountSubject = new BehaviorSubject<number>(0);
  private toastSubject = new Subject<ToastNotification>();
  private destroy$ = new Subject<void>();

  notifications$ = this.notificationsSubject.asObservable();
  unreadCount$ = this.unreadCountSubject.asObservable();
  toastNotifications$ = this.toastSubject.asObservable();

  constructor() {
    // Only poll for notifications when user is authenticated
    this.startPolling();
  }

  private startPolling(): void {
    // Check if user is authenticated
    if (!this.isAuthenticated()) {
      return;
    }

    // Start polling every 30 seconds
    timer(0, 30000)
      .pipe(
        switchMap(() => this.getNotificationSummary()),
        tap(summary => {
          this.updateNotifications(summary.recentNotifications);
          this.updateUnreadCount(summary.unreadCount);
        }),
        takeUntil(this.destroy$),
        repeat()
      )
      .subscribe();
  }

  private isAuthenticated(): boolean {
    return localStorage.getItem(this.TOKEN_KEY) !== null;
  }

  startNotificationPolling(): void {
    if (this.isAuthenticated()) {
      this.startPolling();
    }
  }

  getNotifications(page: number = 1, pageSize: number = 20): Observable<Notification[]> {
    return this.apiService.get<{ success: boolean; data: Notification[] }>(`/api/notifications?page=${page}&pageSize=${pageSize}`).pipe(
      map(response => {
        if (response.success && response.data) {
          this.updateNotifications(response.data);
          return response.data;
        }
        return [];
      }),
      catchError(() => of([]))
    );
  }

  getNotificationSummary(): Observable<NotificationSummary> {
    return this.apiService.get<{ success: boolean; data: NotificationSummary }>('/api/notifications/summary').pipe(
      map(response => {
        if (response.success && response.data) {
          this.updateNotifications(response.data.recentNotifications);
          this.updateUnreadCount(response.data.unreadCount);
          return response.data;
        }
        return { totalNotifications: 0, unreadCount: 0, recentNotifications: [] };
      }),
      catchError(() => of({ totalNotifications: 0, unreadCount: 0, recentNotifications: [] }))
    );
  }

  getUnreadCount(): Observable<number> {
    return this.apiService.get<{ success: boolean; data: number }>('/api/notifications/unread-count').pipe(
      map(response => {
        if (response.success && response.data !== undefined) {
          this.updateUnreadCount(response.data);
          return response.data;
        }
        return 0;
      }),
      catchError(() => of(0))
    );
  }

  markAsRead(notificationId: string): Observable<boolean> {
    return this.apiService.post<{ success: boolean; data: boolean }>(`/api/notifications/${notificationId}/read`, {}).pipe(
      map(response => {
        if (response.success) {
          this.markNotificationAsReadLocally(notificationId);
          return response.data;
        }
        return false;
      }),
      catchError(() => of(false))
    );
  }

  markAllAsRead(): Observable<boolean> {
    return this.apiService.post<{ success: boolean; data: boolean }>('/api/notifications/mark-all-read', {}).pipe(
      map(response => {
        if (response.success) {
          this.markAllNotificationsAsReadLocally();
          return response.data;
        }
        return false;
      }),
      catchError(() => of(false))
    );
  }

  deleteNotification(notificationId: string): Observable<boolean> {
    return this.apiService.delete<{ success: boolean; data: boolean }>(`/api/notifications/${notificationId}`).pipe(
      map(response => {
        if (response.success) {
          this.deleteNotificationLocally(notificationId);
          return response.data;
        }
        return false;
      }),
      catchError(() => of(false))
    );
  }

  showToast(title: string, message: string, type: 'info' | 'success' | 'warning' | 'error' = 'info', duration: number = 5000): void {
    const toast: ToastNotification = {
      id: this.generateId(),
      title,
      message,
      type,
      duration,
      timestamp: Date.now()
    };

    this.toastSubject.next(toast);

    // Auto-remove toast after duration
    setTimeout(() => {
      this.removeToast(toast.id);
    }, duration);
  }

  private removeToast(toastId: string): void {
    // This will be handled by the toast component
  }

  private updateNotifications(notifications: Notification[]): void {
    const currentNotifications = this.notificationsSubject.value;
    const updatedNotifications = [...currentNotifications];
    
    notifications.forEach(newNotification => {
      const existingIndex = updatedNotifications.findIndex(n => n.id === newNotification.id);
      if (existingIndex >= 0) {
        updatedNotifications[existingIndex] = newNotification;
      } else {
        updatedNotifications.unshift(newNotification);
      }
    });

    this.notificationsSubject.next(updatedNotifications);
  }

  private updateUnreadCount(count: number): void {
    this.unreadCountSubject.next(count);
  }

  private markNotificationAsReadLocally(notificationId: string): void {
    const notifications = this.notificationsSubject.value;
    const updatedNotifications = notifications.map(n => 
      n.id === notificationId ? { ...n, isRead: true } : n
    );
    
    this.notificationsSubject.next(updatedNotifications);
    
    // Update unread count
    const unreadCount = updatedNotifications.filter(n => !n.isRead).length;
    this.updateUnreadCount(unreadCount);
  }

  private markAllNotificationsAsReadLocally(): void {
    const notifications = this.notificationsSubject.value;
    const updatedNotifications = notifications.map(n => ({ ...n, isRead: true }));
    
    this.notificationsSubject.next(updatedNotifications);
    this.updateUnreadCount(0);
  }

  private deleteNotificationLocally(notificationId: string): void {
    const notifications = this.notificationsSubject.value;
    const updatedNotifications = notifications.filter(n => n.id !== notificationId);
    
    this.notificationsSubject.next(updatedNotifications);
    
    // Update unread count if the deleted notification was unread
    const deletedNotification = notifications.find(n => n.id === notificationId);
    if (deletedNotification && !deletedNotification.isRead) {
      const unreadCount = updatedNotifications.filter(n => !n.isRead).length;
      this.updateUnreadCount(unreadCount);
    }
  }

  clearNotifications(): void {
    this.notificationsSubject.next([]);
    this.unreadCountSubject.next(0);
  }

  private generateId(): string {
    return Date.now().toString(36) + Math.random().toString(36).substr(2);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
