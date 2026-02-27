import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

export const CHAT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/chat-component/chat-component').then((m) => m.ChatComponent),
  },
];

@NgModule({
  imports: [RouterModule.forChild(CHAT_ROUTES)],
  exports: [RouterModule],
})
export class ChatRoutingModule {}
