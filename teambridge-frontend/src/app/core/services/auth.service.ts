import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { LoginRequest, LoginResponse, User } from '../models/user';
import { API_URL } from '../constants/api.constants';

@Injectable({ providedIn: 'root' })
export class AuthService {

  private readonly API_URL = `${API_URL}/auth`;
  private readonly TOKEN_KEY = 'tb_token';
  private readonly REFRESH_KEY = 'tb_refresh';
  private readonly USER_KEY = 'tb_user';

  private http = inject(HttpClient);
  private router = inject(Router);

  private currentUserSubject = new BehaviorSubject<User | null>(this.getStoredUser());
  currentUser$ = this.currentUserSubject.asObservable();

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.API_URL}/login`, request).pipe(
      tap(response => this.storeSession(response))
    );
  }

  logout(): void {
    const token = this.getToken();
    if (token) {
      this.http.post(`${this.API_URL}/logout`, {}).subscribe({ error: () => {} });
    }
    this.clearSession();
    this.router.navigate(['/auth/login']);
  }

  refreshToken(): Observable<LoginResponse> {
    const refreshToken = this.getRefreshToken();
    return this.http.post<LoginResponse>(`${this.API_URL}/refresh`, { refreshToken }).pipe(
      tap(response => this.storeSession(response))
    );
  }

  getToken(): string | null {
    try { return localStorage.getItem(this.TOKEN_KEY); }
    catch { return null; }
  }

  getRefreshToken(): string | null {
    try { return localStorage.getItem(this.REFRESH_KEY); }
    catch { return null; }
  }

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  hasRole(role: string): boolean {
    return this.getCurrentUser()?.role === role;
  }

  isAdmin(): boolean {
    return this.hasRole('ADMIN');
  }

  isResponsable(): boolean {
    return this.hasRole('RESPONSABLE') || this.isAdmin();
  }

  private storeSession(response: LoginResponse): void {
    try {
      localStorage.setItem(this.TOKEN_KEY, response.token);
      localStorage.setItem(this.REFRESH_KEY, response.refreshToken);
      const user: User = {
        id: response.userId,
        email: response.email,
        nom: response.nom,
        prenom: response.prenom,
        role: response.role,
        photoUrl: response.photoUrl
      };
      localStorage.setItem(this.USER_KEY, JSON.stringify(user));
      this.currentUserSubject.next(user);
    } catch (e) {
      console.error('Failed to store session', e);
    }
  }

  private clearSession(): void {
    try {
      localStorage.removeItem(this.TOKEN_KEY);
      localStorage.removeItem(this.REFRESH_KEY);
      localStorage.removeItem(this.USER_KEY);
    } catch { }
    this.currentUserSubject.next(null);
  }

  private getStoredUser(): User | null {
    try {
      const stored = localStorage.getItem(this.USER_KEY);
      return stored ? JSON.parse(stored) : null;
    } catch { return null; }
  }
}
