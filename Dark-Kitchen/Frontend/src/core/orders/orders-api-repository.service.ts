import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreateOrderRequest } from './models/create-order-request.model';
import { UpdateOrderStateRequest } from './models/update-order-state-request.model';
import { GetOrdersRequest } from './models/get-orders-request.model';
import { OrderResponse } from './models/order-response.model';
import { OrderDetailResponse } from './models/order-detail-response.model';
import { OrderSummaryResponse } from './models/order-summary-response.model';
import { OrderStateResponse } from './models/order-state-response.model';

@Injectable({ providedIn: 'root' })
export class OrdersApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/orders', http);
  }

  create(request: CreateOrderRequest): Observable<OrderResponse> {
    return this.post<OrderResponse>(request);
  }

  getAll(request?: GetOrdersRequest): Observable<OrderSummaryResponse[]> {
    let params = new HttpParams();
    if (request?.dateFrom) params = params.set('dateFrom', request.dateFrom);
    if (request?.dateTo) params = params.set('dateTo', request.dateTo);
    if (request?.status) params = params.set('status', request.status);
    if (request?.address) params = params.set('address', request.address);
    return this.get<OrderSummaryResponse[]>('', params);
  }

  getById(id: string): Observable<OrderDetailResponse> {
    return this.get<OrderDetailResponse>(`/${id}`);
  }

  updateState(id: string, request: UpdateOrderStateRequest): Observable<OrderStateResponse> {
    return this.put<OrderStateResponse>(request, `/${id}/state`);
  }
}
