import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PriceRequest, PriceResponse } from '../../models';

@Injectable({
  providedIn: 'root'
})
export class PricingService {
  private apiUrl = 'http://localhost:51486/api/pricing';

  constructor(private http: HttpClient) { }

  resolvePrice(customerId: number, productId: number, quantity: number): Observable<PriceResponse> {
    const request: PriceRequest = {
      customerId,
      productId,
      quantity
    };
    return this.http.post<PriceResponse>(`${this.apiUrl}/resolve`, request);
  }
}
