import { Routes } from '@angular/router';

export const HR_ROUTES: Routes = [
  { path: '', loadComponent: () => import('./pages/employee-list/employee-list.component').then((m) => m.EmployeeListComponent) },
  { path: ':id', loadComponent: () => import('./pages/employee-detail/employee-detail.component').then((m) => m.EmployeeDetailComponent) },
];
