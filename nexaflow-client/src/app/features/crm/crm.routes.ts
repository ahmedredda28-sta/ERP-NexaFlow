import { Routes } from '@angular/router';

export const CRM_ROUTES: Routes = [
  { path: '', loadComponent: () => import('./pages/customer-list/customer-list.component').then((m) => m.CustomerListComponent) },
  { path: ':id', loadComponent: () => import('./pages/customer-detail/customer-detail.component').then((m) => m.CustomerDetailComponent) },
  { path: 'pipeline', loadComponent: () => import('./pages/kanban-board/kanban-board.component').then((m) => m.KanbanBoardComponent) },
];
