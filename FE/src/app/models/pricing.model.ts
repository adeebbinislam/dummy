export interface PriceRequest {
  customerId: number;
  productId: number;
  quantity: number;
}

export interface PriceResponse {
  productId: number;
  productName: string;
  customerId: number;
  quantity: number;
  basePrice: number;
  finalPrice: number;
  discount?: number;
  discountPercentage?: number;
  appliedRules?: string[];
  priceSource?: string;
  pricingRuleId?: number;
}
