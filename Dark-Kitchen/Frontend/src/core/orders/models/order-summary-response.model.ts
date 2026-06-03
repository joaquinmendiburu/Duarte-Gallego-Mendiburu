import { AddressResponse } from './address-response.model';
import { OrderClientFullResponse } from './order-client-full-response.model';
import { OrderItemSummaryResponse } from './order-item-summary-response.model';

export interface OrderSummaryResponse {
  id: string;
  createdAt: string;
  status: string;
  deliveryType: string;
  client: OrderClientFullResponse;
  address: AddressResponse;
  items: OrderItemSummaryResponse[];
  subtotal: number;
  discount: number;
  subtotalAfterDiscount: number;
  iva: number;
  shippingCost: number;
  total: number;
}
