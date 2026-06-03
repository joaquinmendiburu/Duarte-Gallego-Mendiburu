export interface GetProductsRequest {
  productLine?: string;
  category?: string[];
  name?: string;
  code?: string;
  isActive?: boolean;
}
