import { AddressResponse } from './address-response.model';
import { OrderClientFullResponse } from './order-client-full-response.model';
import { OrderItemResponse } from './order-item-response.model';

export interface OrderDetailResponse {
  id: string;
  createdAt: string;
  status: string;
  deliveryType: string;
  client: OrderClientFullResponse;
  address: AddressResponse;
  items: OrderItemResponse[];
  subtotal: number;
  discount: number;
  subtotalAfterDiscount: number;
  iva: number;
  shippingCost: number;
  total: number;
}
