import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { OrdersApiRepositoryService } from './orders-api-repository.service';
import { CreateOrderRequest } from './models/create-order-request.model';
import { UpdateOrderStateRequest } from './models/update-order-state-request.model';
import { GetOrdersRequest } from './models/get-orders-request.model';
import { OrderResponse } from './models/order-response.model';
import { OrderDetailResponse } from './models/order-detail-response.model';
import { OrderSummaryResponse } from './models/order-summary-response.model';
import { OrderStateResponse } from './models/order-state-response.model';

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
