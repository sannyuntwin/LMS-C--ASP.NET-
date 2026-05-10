import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { map, tap } from 'rxjs/operators';
import { ApiService } from '../../../core/services/api.service';
import { AuthUser } from '../models/auth-user.model';
import { LoginRequest } from '../models/login-request.model';
import { LoginResponse } from '../models/login-response.model';
import { RegisterRequest } from '../models/register-request.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly TOKEN_KEY = 'lms_token';
  private readonly USER_KEY = 'lms_user';
  
  private currentUserSubject = new BehaviorSubject<AuthUser | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private apiService: ApiService) {
    this.loadStoredUser();
  }

  register(request: RegisterRequest): Observable<{ success: boolean; message: string }> {
    return this.apiService.post<{ success: boolean; message: string }>('/api/auth/register', request).pipe(
      map(response => ({
        success: response.success,
        message: response.message || ''
      }))
    );
  }

  login(request: LoginRequest): Observable<{ success: boolean; message: string; user?: AuthUser }> {
    return this.apiService.post<{ success: boolean; message: string; data: LoginResponse }>('/api/auth/login', request).pipe(
      tap(response => {
        if (response.success && response.data) {
          this.storeUserData(response.data);
          this.currentUserSubject.next(this.mapToAuthUser(response.data));
        }
      }),
      map(response => ({
        success: response.success,
        message: response.message || '',
        user: response.success && response.data ? this.mapToAuthUser(response.data) : undefined
      }))
    );
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this.currentUserSubject.next(null);
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getCurrentUser(): AuthUser | null {
    return this.currentUserSubject.value;
  }

  isLoggedIn(): boolean {
    return this.getToken() !== null && this.getCurrentUser() !== null;
  }

  private loadStoredUser(): void {
    const token = this.getToken();
    const userStr = localStorage.getItem(this.USER_KEY);
    
    if (token && userStr) {
      try {
        const user = JSON.parse(userStr) as AuthUser;
        this.currentUserSubject.next(user);
      } catch {
        // Clear corrupted data
        this.logout();
      }
    }
  }

  private storeUserData(loginResponse: LoginResponse): void {
    localStorage.setItem(this.TOKEN_KEY, loginResponse.token);
    localStorage.setItem(this.USER_KEY, JSON.stringify(this.mapToAuthUser(loginResponse)));
  }

  private mapToAuthUser(loginResponse: LoginResponse): AuthUser {
    return {
      userId: loginResponse.userId,
      fullName: loginResponse.fullName,
      email: loginResponse.email,
      role: loginResponse.role
    };
  }
}
