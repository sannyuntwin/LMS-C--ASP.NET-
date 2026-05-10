import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { AuthService } from '../services/auth.service';
import { RegisterRequest } from '../models/register-request.model';

@Component({
  selector: 'app-register-page',
  imports: [RouterLink, FormsModule, PageHeaderComponent, UiCardComponent],
  templateUrl: './register-page.component.html',
  styleUrl: './register-page.component.scss'
})
export class RegisterPageComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  isLoading = false;
  errorMessage = '';
  
  registerRequest: RegisterRequest = {
    fullName: '',
    email: '',
    password: '',
    role: 'Student'
  };

  async onRegister(): Promise<void> {
    if (!this.registerRequest.fullName || !this.registerRequest.email || !this.registerRequest.password) {
      this.errorMessage = 'Please fill in all fields';
      return;
    }

    if (this.registerRequest.password.length < 6) {
      this.errorMessage = 'Password must be at least 6 characters long';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    try {
      const result = await this.authService.register(this.registerRequest).toPromise();
      
      if (result?.success) {
        // After successful registration, redirect to login
        this.router.navigate(['/login']);
      } else {
        this.errorMessage = result?.message || 'Registration failed';
      }
    } catch (error) {
      this.errorMessage = 'An error occurred during registration';
    } finally {
      this.isLoading = false;
    }
  }
}
