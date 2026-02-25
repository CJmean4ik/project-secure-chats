import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'auth/login' },
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth-routing.module').then((m) => m.AuthRoutingModule),
  },
  {
    path: 'chat',
    loadChildren: () =>
      import('./features/chat/chat-routing.module').then((m) => m.ChatRoutingModule),
  },
  { path: '**', redirectTo: 'auth/login' },
];
