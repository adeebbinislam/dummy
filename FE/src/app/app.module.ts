import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { SslBypassInterceptor } from './http-interceptors/ssl-bypass.interceptor';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ProductPricingComponent } from './components/product-pricing/product-pricing.component';
import { CartComponent } from './components/cart/cart.component';
import { PricingComponent } from './components/pricing/pricing.component';

import { CustomersService } from './services/customers/customers.service';
import { ProductsService } from './services/products/products.service';
import { PricingService } from './services/pricing/pricing.service';
import { CartService } from './services/cart/cart.service';

@NgModule({
  declarations: [
    AppComponent,
    ProductPricingComponent,
    CartComponent,
    PricingComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule
  ],
  providers: [
    CustomersService,
    ProductsService,
    PricingService,
    CartService,
    {
      provide: HTTP_INTERCEPTORS,
      useClass: SslBypassInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
