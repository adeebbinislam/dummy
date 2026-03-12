import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { Cart, CartItem } from '../../models';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private apiUrl = '/api/Cart';
  private cartSubject = new BehaviorSubject<Cart | null>(null);
  public cart$ = this.cartSubject.asObservable();

  constructor(private http: HttpClient) { }

  getCart(customerId: number): Observable<Cart> {
    return this.http.get<Cart>(`${this.apiUrl}/${customerId}`).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  addToCart(customerId: number, productId: number, quantity: number): Observable<Cart> {
    const item: CartItem = {
      productId,
      productName: '',
      quantity,
      resolvedUnitPrice: 0,
      lineTotal: 0
    };
    return this.http.post<Cart>(`${this.apiUrl}/${customerId}/items`, item).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  addToCartSimple(customerId: number, productId: number, quantity: number): Observable<any> {
    const payload = { customerId, productId, quantity };
    return this.http.post<any>(`${this.apiUrl}/add`, payload).pipe(
      tap(() => this.getCart(customerId).subscribe())
    );
  }

  updateCartItem(customerId: number, itemId: number, quantity: number): Observable<Cart> {
    return this.http.put<Cart>(`${this.apiUrl}/${customerId}/items/${itemId}`, { quantity }).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  removeCartItem(customerId: number, itemId: number): Observable<Cart> {
    return this.http.delete<Cart>(`${this.apiUrl}/${customerId}/items/${itemId}`).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  clearCart(customerId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${customerId}`).pipe(
      tap(() => this.cartSubject.next(null))
    );
  }
}
