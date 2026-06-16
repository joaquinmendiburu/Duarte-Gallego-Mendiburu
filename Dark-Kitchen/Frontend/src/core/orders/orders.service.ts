import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderRequest, GetOrdersRequest, OrderDetailResponse, OrderResponse, OrderStateResponse, OrderSummaryResponse, UpdateOrderStateRequest } from './models';
import { OrdersApiRepositoryService } from './orders-api-repository.service';

@Injectable({ providedIn: 'root' })
export class OrdersService {
  constructor(private readonly _repository: OrdersApiRepositoryService) {}

  createOrder(request: CreateOrderRequest): Observable<OrderResponse> {
    return this._repository.create(request);
  }

  getOrders(request?: GetOrdersRequest): Observable<OrderSummaryResponse[]> {
    return this._repository.getAll(request);
  }

  getOrderById(id: string): Observable<OrderDetailResponse> {
    return this._repository.getById(id);
  }

  updateOrderState(id: string, request: UpdateOrderStateRequest): Observable<OrderStateResponse> {
    return this._repository.updateState(id, request);
  }
}
