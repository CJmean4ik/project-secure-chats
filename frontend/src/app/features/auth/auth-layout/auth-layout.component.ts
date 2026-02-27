import { Component, signal, OnInit, OnDestroy } from '@angular/core';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import {filter, Subscription} from 'rxjs';
import { ScSegment } from '../../../shared/components/sc-segment/sc-segment';
import { AUTH_OPTIONS, AuthMode } from '../../../shared/constants/auth-mode';

@Component({
  selector: 'app-auth-layout',
  standalone: true,
  imports: [RouterOutlet, ScSegment],
  templateUrl: './auth-layout.component.html',
  styleUrl: './auth-layout.component.css',
})
export class AuthLayoutComponent implements OnInit, OnDestroy {
  protected readonly authOptions = AUTH_OPTIONS;
  protected readonly authMode = signal<AuthMode>(AuthMode.login);
  protected readonly isDarkTheme = signal(this.getInitialTheme());
  protected sub: Subscription | null = null;

  constructor(private router: Router) {}

  ngOnInit(): void {
    this.sub = this.router.events
    .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
    .subscribe(() => this.syncModeFromRoute());

    this.syncModeFromRoute();
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  private getInitialTheme(): boolean {
    if (typeof document === 'undefined') return false;
    const stored = localStorage.getItem('theme');
    if (stored === 'dark' || stored === 'light') {
      document.documentElement.setAttribute('data-theme', stored);
      return stored === 'dark';
    }
    return document.documentElement.getAttribute('data-theme') === 'dark';
  }

  private syncModeFromRoute(): void {
    const url = this.router.url;
    this.authMode.set(url.includes('/register') ? AuthMode.register : AuthMode.login);
  }

  protected toggleTheme(): void {
    const next = !this.isDarkTheme();
    this.isDarkTheme.set(next);
    const value = next ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', value);
    localStorage.setItem('theme', value);
  }

  protected onSegmentChange(value: AuthMode): void {
    if (value === AuthMode.register) {
      this.router.navigate(['/auth/register']);
    } else {
      this.router.navigate(['/auth/login']);
    }
  }
}
