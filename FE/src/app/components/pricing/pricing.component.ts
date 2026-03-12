import { Component, OnInit } from '@angular/core';
import { Customer, Product, PriceResponse } from '../../models';
import { CustomersService } from '../../services/customers/customers.service';
import { ProductsService } from '../../services/products/products.service';
import { PricingService } from '../../services/pricing/pricing.service';
import { CartService } from '../../services/cart/cart.service';

@Component({
  selector: 'app-pricing',
  templateUrl: './pricing.component.html',
  styleUrls: ['./pricing.component.css']
})
export class PricingComponent implements OnInit {
  customers: Customer[] = [];
  products: Product[] = [];
  selectedCustomerId: number | null = null;
  selectedProductId: number | null = null;
  quantity: number = 1;
  priceResponse: PriceResponse | null = null;
  loading: boolean = false;
  error: string | null = null;

  constructor(
    private customersService: CustomersService,
    private productsService: ProductsService,
    private pricingService: PricingService,
    private cartService: CartService
  ) { }

  ngOnInit(): void {
    this.loadCustomers();
    this.loadProducts();
  }

  loadCustomers(): void {
    this.customersService.getCustomers().subscribe({
      next: (customers) => this.customers = customers,
      error: (err) => {
        console.error('Error loading customers:', err);
        this.error = 'Failed to load customers';
      }
    });
  }

  loadProducts(): void {
    this.productsService.getProducts().subscribe({
      next: (products) => this.products = products,
      error: (err) => {
        console.error('Error loading products:', err);
        this.error = 'Failed to load products';
      }
    });
  }

  resolvePrice(): void {
    if (!this.selectedCustomerId || !this.selectedProductId || this.quantity <= 0) {
      this.error = 'Please select customer, product, and enter a valid quantity';
      return;
    }

    this.loading = true;
    this.error = null;
    this.priceResponse = null;

    this.pricingService.resolvePrice(this.selectedCustomerId, this.selectedProductId, this.quantity).subscribe({
      next: (response) => {
        this.priceResponse = response;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Error resolving price: ' + (err.error?.message || err.message);
        this.loading = false;
        this.priceResponse = null;
      }
    });
  }

  addToCart(): void {
    if (!this.selectedCustomerId || !this.selectedProductId || this.quantity <= 0) {
      this.error = 'Please resolve price first';
      return;
    }

    this.loading = true;
    this.error = null;

    this.cartService.addToCartSimple(this.selectedCustomerId, this.selectedProductId, this.quantity).subscribe({
      next: () => {
        this.loading = false;
        alert('Item added to cart successfully!');
      },
      error: (err) => {
        this.error = 'Error adding to cart: ' + (err.error?.message || err.message);
        this.loading = false;
      }
    });
  }
}
