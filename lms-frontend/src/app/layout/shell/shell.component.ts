import { AsyncPipe } from '@angular/common';
import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { LoadingService } from '../../core/services/loading.service';
import { AuthService } from '../../features/auth/services/auth.service';
import { NotificationBellComponent } from '../../shared/components/notification-bell/notification-bell.component';
import { ToastContainerComponent } from '../../shared/components/toast-container/toast-container.component';

type NavItem = {
  label: string;
  path: string;
  shortCode: string;
};

@Component({
  selector: 'app-shell',
  imports: [AsyncPipe, RouterLink, RouterLinkActive, RouterOutlet, NotificationBellComponent, ToastContainerComponent],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.scss'
})
export class ShellComponent implements OnInit, OnDestroy {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly loadingService = inject(LoadingService);
  
  readonly currentUser$ = this.authService.currentUser$;
  
  isMobileNavOpen = false;
  isLoading = false;
  private loadingSubscription?: Subscription;

  get navItems(): NavItem[] {
    const items: NavItem[] = [
      { label: 'Dashboard', path: '/dashboard', shortCode: 'DB' },
      { label: 'Courses', path: '/courses', shortCode: 'CR' }
    ];

    const currentUser = this.authService.getCurrentUser();
    if (currentUser && (currentUser.role === 'Instructor' || currentUser.role === 'Admin')) {
      items.push({ label: 'My Courses', path: '/instructor/courses', shortCode: 'MC' });
      items.push({ label: 'Create Course', path: '/instructor/courses/create', shortCode: 'CC' });
    } else {
      items.push({ label: 'Enrolled Courses', path: '/my-courses', shortCode: 'MY' });
    }

    items.push(
      { label: 'Users', path: '/users', shortCode: 'US' },
      { label: 'Settings', path: '/settings', shortCode: 'ST' }
    );

    return items;
  }

  toggleMobileNav(): void {
    this.isMobileNavOpen = !this.isMobileNavOpen;
  }

  closeMobileNav(): void {
    this.isMobileNavOpen = false;
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  ngOnInit(): void {
    this.loadingSubscription = this.loadingService.isLoading$.subscribe(
      loading => {
        this.isLoading = loading;
      }
    );
  }

  ngOnDestroy(): void {
    this.loadingSubscription?.unsubscribe();
  }
}
