import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav class="sidebar">
      <a routerLink="/dashboard" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Dashboard</a>
      <a routerLink="/crm" routerLinkActive="active">CRM</a>
      <a routerLink="/hr" routerLinkActive="active">HR</a>
    </nav>
  `,
  styles: [
    `.sidebar { width: 220px; background: #1f2937; color: white; padding: 1rem; display: flex; flex-direction: column; gap: 0.75rem; }`,
    `.sidebar a { color: white; text-decoration: none; padding: 0.6rem 0.75rem; border-radius: 6px; }`,
    `.sidebar a.active { background: #374151; }`,
  ],
})
export class SidebarComponent {}
