export interface ProductResponse {
  id: string;
  code: string;
  name: string;
  description: string;
  productLine: string;
  category: string;
  price: number;
  isActive: boolean;
  imageUrls: string[];
}
