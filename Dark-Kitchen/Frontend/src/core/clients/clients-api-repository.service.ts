import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreateUserRequest } from '../users/models/create-user-request.model';
import { UserResponse } from '../users/models/user-response.model';
import { GetClientOrdersRequest } from './models/get-client-orders-request.model';
import { ClientOrderSummaryResponse } from './models/client-order-summary-response.model';

@Injectable({ providedIn: 'root' })
export class ClientsApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/clients', http);
  }

  register(request: CreateUserRequest): Observable<UserResponse> {
    return this.post<UserResponse>(request);
  }

  getClientOrders(id: string, request?: GetClientOrdersRequest): Observable<ClientOrderSummaryResponse[]> {
    let params = new HttpParams();
    if (request?.status) params = params.set('status', request.status);
    if (request?.dateFrom) params = params.set('dateFrom', request.dateFrom);
    if (request?.dateTo) params = params.set('dateTo', request.dateTo);
    return this.get<ClientOrderSummaryResponse[]>(`/${id}/orders`, params);
  }
}
