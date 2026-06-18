import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { UserResponse, UserRole } from '../models/uims.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = environment.authUrl;

  // Signals for state management
  currentUser = signal<UserResponse | null>(null);
  isAuthenticated = computed(() => this.currentUser() !== null);

  constructor(private http: HttpClient) {
    this.loadUserFromStorage();
  }

  private loadUserFromStorage() {
    const userStr = localStorage.getItem('user');
    const token = localStorage.getItem('token');
    if (userStr && token) {
      try {
        const user = JSON.parse(userStr);
        // Role comes as string from backend, ensure it's valid
        if (user.role && typeof user.role === 'string') {
          const validRoles = Object.values(UserRole);
          if (!validRoles.includes(user.role)) {
            user.role = UserRole.Faculty; // default role
          }
        }
        this.currentUser.set(user);
      } catch {
        this.logout();
      }
    }
  }

  login(credentials: { email: string; password: string }): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, credentials).pipe(
      tap(res => {
        if (res && res.token) {
          const user = { ...res.user };
          // Role comes as string from backend, ensure it's valid
          if (user.role && typeof user.role === 'string') {
            const validRoles = Object.values(UserRole);
            if (!validRoles.includes(user.role)) {
              user.role = UserRole.Faculty; // default role
            }
          }
          localStorage.setItem('token', res.token);
          localStorage.setItem('user', JSON.stringify(user));
          this.currentUser.set(user);
        }
      })
    );
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.currentUser.set(null);
  }

  hasRole(roles: (UserRole | string)[]): boolean {
    const user = this.currentUser();
    if (!user) return false;
    return roles.includes(user.role);
  }

  get token(): string | null {
    return localStorage.getItem('token');
  }
}
