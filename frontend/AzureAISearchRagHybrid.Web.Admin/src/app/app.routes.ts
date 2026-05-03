import { Routes } from '@angular/router';
import { adminGuard } from './core/guards/admin.guard';

export const appRoutes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: '',
    loadComponent: () =>
      import('./layout/admin-layout/admin-layout.component').then(m => m.AdminLayoutComponent),
    canActivate: [adminGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'data-sources',
        loadComponent: () =>
          import('./features/data-sources/data-sources-list/data-sources-list.component').then(m => m.DataSourcesListComponent)
      },
      {
        path: 'data-sources/new',
        loadComponent: () =>
          import('./features/data-sources/data-source-form/data-source-form.component').then(m => m.DataSourceFormComponent)
      },
      {
        path: 'data-sources/:id/edit',
        loadComponent: () =>
          import('./features/data-sources/data-source-form/data-source-form.component').then(m => m.DataSourceFormComponent)
      },
      {
        path: 'import-jobs',
        loadComponent: () =>
          import('./features/import-jobs/import-jobs-list/import-jobs-list.component').then(m => m.ImportJobsListComponent)
      },
      {
        path: 'import-jobs/:id',
        loadComponent: () =>
          import('./features/import-jobs/import-job-detail/import-job-detail.component').then(m => m.ImportJobDetailComponent)
      },
      {
        path: 'rag-settings',
        loadComponent: () =>
          import('./features/rag-settings/rag-settings.component').then(m => m.RagSettingsComponent)
      },
      {
        path: 'prompt-templates',
        loadComponent: () =>
          import('./features/prompt-templates/prompt-templates-list/prompt-templates-list.component').then(m => m.PromptTemplatesListComponent)
      },
      {
        path: 'prompt-templates/new',
        loadComponent: () =>
          import('./features/prompt-templates/prompt-template-form/prompt-template-form.component').then(m => m.PromptTemplateFormComponent)
      },
      {
        path: 'prompt-templates/:id/edit',
        loadComponent: () =>
          import('./features/prompt-templates/prompt-template-form/prompt-template-form.component').then(m => m.PromptTemplateFormComponent)
      },
      {
        path: 'document-reviews',
        loadComponent: () =>
          import('./features/document-reviews/document-reviews-list/document-reviews-list.component').then(m => m.DocumentReviewsListComponent)
      },
      {
        path: 'document-reviews/:id',
        loadComponent: () =>
          import('./features/document-reviews/document-review-detail/document-review-detail.component').then(m => m.DocumentReviewDetailComponent)
      },
      {
        path: 'diagnostics',
        loadComponent: () =>
          import('./features/diagnostics/diagnostics.component').then(m => m.DiagnosticsComponent)
      },
      {
        path: 'ai-models',
        loadComponent: () =>
          import('./features/ai-models/ai-models-list/ai-models-list.component').then(m => m.AiModelsListComponent)
      },
      {
        path: 'ai-models/new',
        loadComponent: () =>
          import('./features/ai-models/ai-model-form/ai-model-form.component').then(m => m.AiModelFormComponent)
      },
      {
        path: 'ai-models/:id/edit',
        loadComponent: () =>
          import('./features/ai-models/ai-model-form/ai-model-form.component').then(m => m.AiModelFormComponent)
      },
      {
        path: 'search-indexes',
        loadComponent: () =>
          import('./features/search-indexes/search-indexes-list/search-indexes-list.component').then(m => m.SearchIndexesListComponent)
      },
      {
        path: 'search-indexes/new',
        loadComponent: () =>
          import('./features/search-indexes/search-index-form/search-index-form.component').then(m => m.SearchIndexFormComponent)
      },
      {
        path: 'search-indexes/:id/edit',
        loadComponent: () =>
          import('./features/search-indexes/search-index-form/search-index-form.component').then(m => m.SearchIndexFormComponent)
      },
      {
        path: 'users',
        loadComponent: () =>
          import('./features/users/users-list/users-list.component').then(m => m.UsersListComponent)
      },
      {
        path: 'app-settings',
        loadComponent: () =>
          import('./features/app-settings/app-settings.component').then(m => m.AppSettingsComponent)
      },
      {
        path: 'change-password',
        loadComponent: () =>
          import('./features/auth/change-password/change-password.component').then(m => m.ChangePasswordComponent)
      }
    ]
  },
  { path: '**', redirectTo: '/dashboard' }
];
