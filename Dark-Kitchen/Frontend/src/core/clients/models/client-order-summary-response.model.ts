import { AddressResponse } from '../../orders/models/address-response.model';
import { OrderClientBasicResponse } from '../../orders/models/order-client-basic-response.model';

export interface ClientOrderSummaryResponse {
  id: string;
  createdAt: string;
  status: string;
  deliveryType: string;
  client: OrderClientBasicResponse;
  address: AddressResponse;
  subtotal: number;
  discount: number;
  subtotalAfterDiscount: number;
  iva: number;
  shippingCost: number;
  total: number;
  totalProducts: number;
}
