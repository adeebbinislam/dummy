import { Component, OnInit } from '@angular/core';
import { Cart, Customer } from '../../models';
import { CartService } from '../../services/cart/cart.service';
import { CustomersService } from '../../services/customers/customers.service';

@Component({
  selector: 'app-cart',
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.css']
})
export class CartComponent implements OnInit {
  customers: Customer[] = [];
  selectedCustomerId: number | null = null;
  cart: Cart | null = null;
  loading: boolean = false;
  error: string | null = null;

  constructor(
    private customersService: CustomersService,
    private cartService: CartService
  ) { }

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    console.log('Loading customers...');
    this.customersService.getCustomers().subscribe({
      next: (customers) => {
        console.log('Customers loaded:', customers);
        // if (customers && customers.length > 0) {
        //   console.log('First customer:', customers[0]);
        //   console.log('Customer fields:', Object.keys(customers[0]));
        //   console.log('Customer ID field value:', customers[0].id);
        //   console.log('All possible ID fields:', {
        //     id: customers[0].id,
        //     customerId: (customers[0] as any).customerId,
        //     customerID: (customers[0] as any).customerID,
        //     Id: (customers[0] as any).Id
        //   });
        // }
        this.customers = customers;
      },
      error: (err) => {
        console.error('Error loading customers:', err);
        this.error = 'Failed to load customers';
      }
    });
  }

  onCustomerChange(): void {
    console.log('Customer changed. Selected ID (raw):', this.selectedCustomerId);
    console.log('Type of selectedCustomerId:', typeof this.selectedCustomerId);
    
    // Convert to number if it's a string
    // if (this.selectedCustomerId && typeof this.selectedCustomerId === 'string') {
    //   this.selectedCustomerId = parseInt(this.selectedCustomerId, 10);
    //   console.log('Converted to number:', this.selectedCustomerId);
    // }
    
    if (!this.selectedCustomerId) {
      console.log('No valid customer selected, clearing cart');
      this.cart = null;
      return;
    }
    console.log('Customer selected, loading cart...');
    this.loadCart();
  }

  loadCart(): void {
    if (!this.selectedCustomerId) {
      return;
    }

    console.log('Loading cart for customer ID:', this.selectedCustomerId);
    this.loading = true;
    this.error = null;
    this.cart = null;

    this.cartService.getCart(this.selectedCustomerId).subscribe({
      next: (cart) => {
        console.log('Cart received:', cart);
        this.cart = cart;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading cart:', err);
        this.error = 'Error loading cart: ' + (err.error?.message || err.message);
        this.loading = false;
        this.cart = null;
      }
    });
  }

  testFunction(): void {
    console.log('Test function called. Current selectedCustomerId:', this.selectedCustomerId);
    console.log('Available customers:', this.customers);
    console.log('Raw customer objects:', JSON.stringify(this.customers, null, 2));
    
    if (this.customers.length > 0) {
      console.log('First customer object:', this.customers[0]);
      console.log('First customer keys:', Object.keys(this.customers[0]));
    }
    
    let message = `Selected Customer ID: ${this.selectedCustomerId}\nAvailable Customers: ${this.customers.length}\n\n`;
    this.customers.forEach((customer, index) => {
      message += `Customer ${index}: ${JSON.stringify(customer)}\n\n`;
    });
    
    alert(message);
  }
}
