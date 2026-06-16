import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateUserRequest, UserResponse } from '../users/models';
import { ClientsApiRepositoryService } from './clients-api-repository.service';
import { ClientOrderSummaryResponse, GetClientOrdersRequest } from './models';

@Injectable({ providedIn: 'root' })
export class ClientsService {
  constructor(private readonly _repository: ClientsApiRepositoryService) {}

  register(request: CreateUserRequest): Observable<UserResponse> {
    return this._repository.register(request);
  }

  getClientOrders(id: string, request?: GetClientOrdersRequest): Observable<ClientOrderSummaryResponse[]> {
    return this._repository.getClientOrders(id, request);
  }
}
