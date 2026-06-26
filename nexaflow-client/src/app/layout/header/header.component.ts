import { Component } from '@angular/core';

@Component({
  selector: 'app-header',
  standalone: true,
  template: `
    <header class="header">
      <h3>NexaFlow</h3>
    </header>
  `,
  styles: [
    `.header { background: white; padding: 1rem 1.25rem; border-bottom: 1px solid #e5e7eb; }`,
  ],
})
export class HeaderComponent {}
