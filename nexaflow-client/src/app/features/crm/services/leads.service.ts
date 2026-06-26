import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { CrmState } from '../../../core/state/crm.state';
import { LeadDto, UpdateLeadStageDto } from '../../../shared/models/crm.models';

@Injectable({ providedIn: 'root' })
export class LeadsService {
  constructor(
    private api: ApiService,
    private state: CrmState,
  ) {}

  loadAll(): Observable<LeadDto[]> {
    return this.api.get<LeadDto[]>('leads').pipe(
      tap((data) => this.state.setLeads(data)),
    );
  }

  updateStage(id: string, dto: UpdateLeadStageDto): Observable<LeadDto> {
    return this.api.patch<LeadDto>(`leads/${id}`, dto).pipe(
      tap((updated) => this.state.updateLeadStage(updated.id, updated.stage)),
    );
  }
}
