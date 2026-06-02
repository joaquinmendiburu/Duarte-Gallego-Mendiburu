import { ProductSummaryResponse } from '../../products/models/product-summary-response.model';

export interface PromotionResponse {
  id: string;
  name: string;
  validFrom: string;
  validTo: string;
  discountPercentage: number;
  products: ProductSummaryResponse[];
}
