import { Injectable, computed, signal } from '@angular/core';
import { CustomerDto, LeadDto } from '../../shared/models/crm.models';

@Injectable({ providedIn: 'root' })
export class CrmState {
  private _customers = signal<CustomerDto[]>([]);
  private _leads = signal<LeadDto[]>([]);
  private _searchQuery = signal('');
  private _statusFilter = signal<string>('all');
  private _isLoading = signal(false);
  private _selectedId = signal<string | null>(null);

  customers = this._customers.asReadonly();
  leads = this._leads.asReadonly();
  isLoading = this._isLoading.asReadonly();

  filteredCustomers = computed(() => {
    const query = this._searchQuery().toLowerCase();
    const status = this._statusFilter();
    return this._customers().filter((customer) => {
      const matchesStatus = status === 'all' || customer.status === status;
      const matchesQuery = !query || `${customer.name} ${customer.email ?? ''}`.toLowerCase().includes(query);
      return matchesStatus && matchesQuery;
    });
  });

  leadsByStage = computed(() => {
    const grouped = new Map<string, LeadDto[]>();
    this._leads().forEach((lead) => {
      const stage = lead.stage;
      const existing = grouped.get(stage) ?? [];
      existing.push(lead);
      grouped.set(stage, existing);
    });
    return grouped;
  });

  setCustomers(data: CustomerDto[]) { this._customers.set(data); }
  setLeads(data: LeadDto[]) { this._leads.set(data); }
  setLoading(v: boolean) { this._isLoading.set(v); }
  setSearch(q: string) { this._searchQuery.set(q); }
  setFilter(f: string) { this._statusFilter.set(f); }
  addCustomer(c: CustomerDto) { this._customers.update((list) => [...list, c]); }
  updateCustomer(updated: CustomerDto) { this._customers.update((list) => list.map((c) => c.id === updated.id ? updated : c)); }
  removeCustomer(id: string) { this._customers.update((list) => list.filter((c) => c.id !== id)); }
  updateLeadStage(leadId: string, newStage: string) { this._leads.update((list) => list.map((l) => l.id === leadId ? { ...l, stage: newStage as LeadDto['stage'] } : l)); }
}
