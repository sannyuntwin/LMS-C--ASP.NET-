import { Component, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { AuthService } from '../services/auth.service';
import { LoginRequest } from '../models/login-request.model';
import { NotificationService } from '../../notifications/services/notification.service';

@Component({
  selector: 'app-login-page',
  imports: [RouterLink, FormsModule, PageHeaderComponent, UiCardComponent],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.scss'
})
export class LoginPageComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly notificationService = inject(NotificationService);

  isLoading = false;
  errorMessage = '';
  
  loginRequest: LoginRequest = {
    email: '',
    password: ''
  };

  async onLogin(): Promise<void> {
    if (!this.loginRequest.email || !this.loginRequest.password) {
      this.errorMessage = 'Please fill in all fields';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    try {
      const result = await this.authService.login(this.loginRequest).toPromise();
      
      if (result?.success) {
        this.notificationService.startNotificationPolling();
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') || '/';
        this.router.navigate([returnUrl]);
      } else {
        this.errorMessage = result?.message || 'Login failed';
      }
    } catch (error) {
      if (error instanceof HttpErrorResponse && error.error?.message) {
        this.errorMessage = error.error.message;
      } else {
        this.errorMessage = 'An error occurred during login';
      }
    } finally {
      this.isLoading = false;
    }
  }
}
