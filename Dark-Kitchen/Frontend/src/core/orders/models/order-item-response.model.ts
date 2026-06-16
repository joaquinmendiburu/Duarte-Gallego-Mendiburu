import { AppliedPromotionResponse } from '../../promotions/models/applied-promotion-response.model';

export interface OrderItemResponse {
  productCode: string;
  name: string;
  quantity: number;
  unitPrice: number;
  appliedPromotion?: AppliedPromotionResponse;
  lineTotal: number;
}
