import { AddressResponse } from './address-response.model';
import { OrderItemResponse } from './order-item-response.model';

export interface OrderResponse {
  id: string;
  clientId: string;
  status: string;
  createdAt: string;
  deliveryType: string;
  address: AddressResponse;
  items: OrderItemResponse[];
  subtotal: number;
  discount: number;
  subtotalAfterDiscount: number;
  iva: number;
  shippingCost: number;
  total: number;
}
