export interface CartItem {
  id?: number;
  productId: number;
  productName: string;
  quantity: number;
  resolvedUnitPrice: number;
  lineTotal: number;
  priceSource?: string;
}

export interface Cart {
  customerId: number;
  items: CartItem[];
  totalAmount: number;
}
