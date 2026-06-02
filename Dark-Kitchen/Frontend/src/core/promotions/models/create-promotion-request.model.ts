export interface CreatePromotionRequest {
  name: string;
  validFrom: string;
  validTo: string;
  discountPercentage: number;
}
