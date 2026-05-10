import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const instructorGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const currentUser = authService.getCurrentUser();
  
  if (!currentUser) {
    router.navigate(['/login'], { 
      queryParams: { returnUrl: state.url } 
    });
    return false;
  }

  // Check if user is Instructor or Admin
  if (currentUser.role === 'Instructor' || currentUser.role === 'Admin') {
    return true;
  }

  // Redirect to dashboard with forbidden message or just dashboard
  router.navigate(['/dashboard']);
  return false;
};
