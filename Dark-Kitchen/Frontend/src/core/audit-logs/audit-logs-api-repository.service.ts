import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { GetAuditLogsRequest } from './models/get-audit-logs-request.model';
import { AuditLogResponse } from './models/audit-log-response.model';

@Injectable({ providedIn: 'root' })
export class AuditLogsApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/audit-logs', http);
  }

  getAuditLogs(request?: GetAuditLogsRequest): Observable<AuditLogResponse[]> {
    let params = new HttpParams();
    if (request?.entityName) params = params.set('entityName', request.entityName);
    if (request?.entityId) params = params.set('entityId', request.entityId);
    if (request?.dateFrom) params = params.set('dateFrom', request.dateFrom);
    if (request?.dateTo) params = params.set('dateTo', request.dateTo);
    return this.get<AuditLogResponse[]>('', params);
  }
}
