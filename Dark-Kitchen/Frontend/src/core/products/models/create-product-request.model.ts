export interface CreateProductRequest {
  code: string;
  name: string;
  description: string;
  productLine: string;
  category: string;
  price: number;
  isActive: boolean;
}
