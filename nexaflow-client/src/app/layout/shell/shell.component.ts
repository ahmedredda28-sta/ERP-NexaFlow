import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from '../header/header.component';
import { SidebarComponent } from '../sidebar/sidebar.component';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, HeaderComponent, SidebarComponent],
  template: `
    <div class="shell-container">
      <app-sidebar></app-sidebar>
      <main class="content-area">
        <app-header></app-header>
        <router-outlet></router-outlet>
      </main>
    </div>
  `,
  styles: [
    `.shell-container { display: flex; min-height: 100vh; background: #f5f7fb; }`,
    `.content-area { flex: 1; display: flex; flex-direction: column; }`,
  ],
})
export class ShellComponent {}
