import { AsyncPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { LoadingService } from '../../core/services/loading.service';
import { API_BASE_URL } from '../../core/tokens/api-base-url.token';

type NavItem = {
  label: string;
  path: string;
  shortCode: string;
};

@Component({
  selector: 'app-shell',
  imports: [AsyncPipe, RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.scss'
})
export class ShellComponent {
  readonly loading$ = inject(LoadingService).isLoading$;
  readonly apiBaseUrl = inject(API_BASE_URL);
  isMobileNavOpen = false;

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', path: '/dashboard', shortCode: 'DB' },
    { label: 'Courses', path: '/courses', shortCode: 'CR' },
    { label: 'My Courses', path: '/my-courses', shortCode: 'MY' },
    { label: 'Users', path: '/users', shortCode: 'US' },
    { label: 'Settings', path: '/settings', shortCode: 'ST' }
  ];

  toggleMobileNav(): void {
    this.isMobileNavOpen = !this.isMobileNavOpen;
  }

  closeMobileNav(): void {
    this.isMobileNavOpen = false;
  }
}
