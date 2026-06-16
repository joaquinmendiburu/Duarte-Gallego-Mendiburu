import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreateOrderRequest, GetOrdersRequest, OrderDetailResponse, OrderResponse, OrderStateResponse, OrderSummaryResponse, UpdateOrderStateRequest } from './models';

@Injectable({ providedIn: 'root' })
export class OrdersApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('/orders', http);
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
