import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  template: `
    <div style="padding: 2rem;">
      <h2>Login</h2>
      <button (click)="goToDashboard()">Login</button>
    </div>
  `,
})
export class LoginComponent {
  constructor(private router: Router) {}

  goToDashboard() {
    this.router.navigate(['/dashboard']);
  }
}
