import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const appRoutes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login.component').then(
        (m) => m.LoginComponent
      )
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register/register.component').then(
        (m) => m.RegisterComponent
      )
  },
  {
    path: 'activate',
    loadComponent: () =>
      import('./features/auth/activate/activate.component').then(
        (m) => m.ActivateComponent
      )
  },
  {
    path: 'chat',
    loadComponent: () =>
      import('./features/chat/chat-layout/chat-layout.component').then(
        (m) => m.ChatLayoutComponent
      ),
    canActivate: [authGuard],
    children: [
      {
        path: ':id',
        loadComponent: () =>
          import('./features/chat/message-thread/message-thread.component').then(
            (m) => m.MessageThreadComponent
          )
      }
    ]
  },
  {
    path: 'documents',
    loadComponent: () =>
      import('./features/documents/my-documents/my-documents.component').then(
        (m) => m.MyDocumentsComponent
      ),
    canActivate: [authGuard]
  },
  {
    path: 'settings',
    loadComponent: () =>
      import('./features/settings/user-settings/user-settings.component').then(
        (m) => m.UserSettingsComponent
      ),
    canActivate: [authGuard]
  },
  {
    path: 'change-password',
    loadComponent: () =>
      import('./features/auth/change-password/change-password.component').then(
        (m) => m.ChangePasswordComponent
      ),
    canActivate: [authGuard]
  },
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'chat'
  },
  {
    path: '**',
    redirectTo: 'chat'
  }
];
