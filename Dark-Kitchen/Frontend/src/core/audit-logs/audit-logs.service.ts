import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AuditLogsApiRepositoryService } from './audit-logs-api-repository.service';
import { AuditLogResponse, GetAuditLogsRequest } from './models';

@Injectable({ providedIn: 'root' })
export class AuditLogsService {
  constructor(private readonly _repository: AuditLogsApiRepositoryService) {}

  getAuditLogs(request?: GetAuditLogsRequest): Observable<AuditLogResponse[]> {
    return this._repository.getAuditLogs(request);
  }
}
