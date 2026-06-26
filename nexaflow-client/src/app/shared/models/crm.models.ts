export interface CustomerDto {
  id: string;
  name: string;
  email?: string;
  phone?: string;
  company?: string;
  status: 'Active' | 'Inactive' | 'Lead' | 'Churned';
  assignedToName?: string;
  leadsCount: number;
  createdAt: string;
}

export interface CreateCustomerDto {
  name: string;
  email?: string;
  phone?: string;
  company?: string;
  notes?: string;
  assignedToId?: string;
}

export interface LeadDto {
  id: string;
  title: string;
  value: number;
  stage: 'Prospect' | 'Qualified' | 'Proposal' | 'Negotiation' | 'Won' | 'Lost';
  customerId: string;
  customerName: string;
  assignedToName?: string;
  expectedCloseDate?: string;
}

export interface UpdateLeadStageDto {
  stage: string;
}
