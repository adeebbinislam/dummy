import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ProductPricingComponent } from './components/product-pricing/product-pricing.component';
import { CartComponent } from './components/cart/cart.component';
import { PricingComponent } from './components/pricing/pricing.component';

const routes: Routes = [
  { path: '', redirectTo: '/resolve-price', pathMatch: 'full' },
  { path: 'resolve-price', component: PricingComponent },
  { path: 'pricing', component: ProductPricingComponent },
  { path: 'cart', component: CartComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
