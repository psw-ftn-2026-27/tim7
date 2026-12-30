import { httpResource } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../core/auth/auth';
import { ProductForSaleDto } from '../api/payment-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-payment-home',
  template: `
    <div class="stack">
      <div class="page-header">
        <div>
          <span class="badge badge--payment">Payment</span>
          <h1>Payment</h1>
          <p>Your wallet and, for administrators, the wallets of all users.</p>
        </div>
      </div>
      <nav class="subnav" aria-label="Payment pages">
        <a routerLink="/payment/wallet">My wallet</a>
        <a routerLink="/payment/cart">My cart</a>
        @if (isAdministrator()) {
          <a routerLink="/payment/users">Users and wallets</a>
        }
        @if (hasProductsForSale()) {
          <a routerLink="/payment/discounts">My discounts</a>
        }
        @if (hasToursForSale()) {
          <a routerLink="/payment/safe-purchase">Safe purchase</a>
        }
        @if (isExplorer()) {
          <a routerLink="/payment/discounted-tours">Discounted tours</a>
          <a routerLink="/payment/sales-analytics">Sales analytics</a>
        }
      </nav>
    </div>
  `,
})
export class PaymentHome {
  private readonly auth = inject(Auth);

  protected readonly isAdministrator = computed(
    () => this.auth.user()?.roles.includes('administrator') ?? false,
  );

  // Only an explorer buys tours, so only an explorer sees the discounted tours (P4).
  // Every explorer sees the sales analytics, because an author with no product for sale can
  // still have sales.
  protected readonly isExplorer = computed(
    () => this.auth.user()?.roles.includes('explorer') ?? false,
  );

  protected readonly productsForSale = httpResource<ProductForSaleDto[]>(
    () => '/api/payment/discounts/products-for-sale',
  );

  // Only an author with at least one product for sale manages discounts. A user without
  // the explorer role gets an error from the read, so the link stays hidden for them too.
  protected readonly hasProductsForSale = computed(
    () => this.productsForSale.hasValue() && this.productsForSale.value().length > 0,
  );

  // Safe purchase is only for tours, so other products for sale do not show its link.
  protected readonly hasToursForSale = computed(
    () =>
      this.productsForSale.hasValue() &&
      this.productsForSale.value().some((product) => product.kind === 'Tour'),
  );
}
