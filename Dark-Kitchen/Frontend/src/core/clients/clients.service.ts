import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ClientsApiRepositoryService } from './clients-api-repository.service';
import { CreateUserRequest } from '../users/models/create-user-request.model';
import { UserResponse } from '../users/models/user-response.model';
import { GetClientOrdersRequest } from './models/get-client-orders-request.model';
import { ClientOrderSummaryResponse } from './models/client-order-summary-response.model';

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
