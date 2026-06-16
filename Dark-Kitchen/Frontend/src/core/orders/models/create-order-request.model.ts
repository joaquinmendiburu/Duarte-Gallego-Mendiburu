import { AddressRequest } from './address-request.model';
import { OrderItemRequest } from './order-item-request.model';

export interface CreateOrderRequest {
  deliveryType?: string;
  address?: AddressRequest;
  items?: OrderItemRequest[];
}
