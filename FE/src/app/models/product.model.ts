export interface Product {
  id: number;
  name: string;
  description: string;
  basePrice: number;
  category?: string;
  sku?: string;
}
