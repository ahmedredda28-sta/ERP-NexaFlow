import { Component, inject, OnInit } from '@angular/core';
import { NgFor } from '@angular/common';
import { CrmState } from '../../../../core/state/crm.state';

@Component({
  selector: 'app-customer-list',
  standalone: true,
  template: `
    <div style="padding: 1rem;">
      <h3>Customers</h3>
      <ul>
        <li *ngFor="let customer of crmState.filteredCustomers()">
          {{ customer.name }} - {{ customer.status }}
        </li>
      </ul>
    </div>
  `,
  imports: [NgFor],
})
export class CustomerListComponent implements OnInit {
  crmState = inject(CrmState);

  ngOnInit() {
    this.crmState.setCustomers([
      { id: '1', name: 'Ahmed Co', status: 'Active', email: 'a@a.com', leadsCount: 2, createdAt: '2024-01-01' },
    ]);
  }
}
