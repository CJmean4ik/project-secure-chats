import { Injectable, signal, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap, catchError, of, map, finalize, shareReplay } from 'rxjs';
import { API_BASE } from '../api/api.config';
import type { ApiResponse, LoginRequest, RegisterRequest } from './models/auth.types';

const CSRF_COOKIE_NAME = 'X-CSRF-TOKEN';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  readonly isAuthenticated = signal<boolean>(false);
  readonly loginError = signal<string | null>(null);
  readonly registerError = signal<string | null>(null);

  private sessionCheckInFlight$: Observable<boolean> | null = null;

  login(credentials: LoginRequest): Observable<ApiResponse> {
    this.loginError.set(null);
    return this.http
      .post<ApiResponse>(`${API_BASE}/user/login`, credentials, {
        withCredentials: true,
      })
      .pipe(
        tap((res) => {
          if (res.isSuccess) {
            this.isAuthenticated.set(true);
          }
        }),
        catchError((err) => {
          const msg =
            err?.error?.error?.message ??
            err?.error?.message ??
            'Виникла помилка входу';
          this.loginError.set(msg);
          return of({
            isSuccess: false,
            message: msg,
            error: err?.error?.error ?? null,
          } as ApiResponse);
        }),
      );
  }

  register(payload: RegisterRequest): Observable<ApiResponse> {
    this.registerError.set(null);
    return this.http
      .post<ApiResponse>(`${API_BASE}/user/register`, payload, {
        withCredentials: true,
      })
      .pipe(
        tap((res) => {
          if (res.isSuccess) {
            this.isAuthenticated.set(true);
          }
        }),
        catchError((err) => {
          const msg =
            err?.error?.error?.message ??
            err?.error?.message ??
            'Виникла помилка реєстрації';
          this.registerError.set(msg);
          return of({
            isSuccess: false,
            message: msg,
            error: err?.error?.error ?? null,
          } as ApiResponse);
        }),
      );
  }

  checkSession(): Observable<boolean> {
    if (this.sessionCheckInFlight$) {
      return this.sessionCheckInFlight$;
    }
    this.sessionCheckInFlight$ = this.http
      .get<unknown>(`${API_BASE}/user/me`, { withCredentials: true })
      .pipe(
        tap(() => this.isAuthenticated.set(true)),
        map(() => true),
        catchError(() =>
          this.refresh().pipe(
            map((res) => {
              if (res.isSuccess) {
                this.isAuthenticated.set(true);
                return true;
              }
              this.isAuthenticated.set(false);
              return false;
            }),
            catchError(() => {
              this.isAuthenticated.set(false);
              return of(false);
            }),
          ),
        ),
        finalize(() => {
          this.sessionCheckInFlight$ = null;
        }),
        shareReplay(1),
      );
    return this.sessionCheckInFlight$;
  }

  refresh(): Observable<ApiResponse> {
    return this.http
      .post<ApiResponse>(`${API_BASE}/user/refresh`, {}, { withCredentials: true })
      .pipe(
        tap((res) => {
          if (res.isSuccess) {
            this.isAuthenticated.set(true);
          }
        }),
        catchError(() => {
          this.isAuthenticated.set(false);
          return of({ isSuccess: false, message: '', error: null });
        }),
      );
  }

  async logout(): Promise<void> {
    this.isAuthenticated.set(false);
    await this.router.navigate(['/auth/login']);
  }

  getCsrfToken(): string | null {
    if (typeof document === 'undefined') return null;
    const match = document.cookie.match(
      new RegExp(`(?:^|;\\s*)${CSRF_COOKIE_NAME}=([^;]*)`),
    );
    return match ? decodeURIComponent(match[1]) : null;
  }

}
