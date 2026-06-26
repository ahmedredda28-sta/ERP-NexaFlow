import { Component } from '@angular/core';
import { Routes } from '@angular/router';

@Component({
  selector: 'app-placeholder',
  standalone: true,
  template: '<h2>Dashboard</h2>',
})
class PlaceholderComponent {}

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then((m) => m.AUTH_ROUTES),
  },
  {
    path: '',
    loadComponent: () => import('./layout/shell/shell.component').then((m) => m.ShellComponent),
    children: [
      { path: 'dashboard', component: PlaceholderComponent },
      {
        path: 'crm',
        loadChildren: () => import('./features/crm/crm.routes').then((m) => m.CRM_ROUTES),
      },
      {
        path: 'hr',
        loadChildren: () => import('./features/hr/hr.routes').then((m) => m.HR_ROUTES),
      },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
    ],
  },
  { path: '**', redirectTo: '' },
];
