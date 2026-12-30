import { Routes } from '@angular/router';
import { MyDiscounts } from './discount-management/my-discounts/my-discounts';
import { PaymentHome } from './payment-home/payment-home';
import { MySafePurchaseTours } from './safe-purchase-management/my-safe-purchase-tours/my-safe-purchase-tours';
import { SafePurchase } from './safe-purchasing/safe-purchase/safe-purchase';
import { MySales } from './sales-analytics/my-sales/my-sales';
import { DiscountedTours } from './tour-purchasing/discounted-tours/discounted-tours';
import { MyCart } from './tour-purchasing/my-cart/my-cart';
import { TourOffer } from './tour-purchasing/tour-offer/tour-offer';
import { UserWallets } from './wallet-administration/user-wallets/user-wallets';
import { MyWallet } from './wallet-browsing/my-wallet/my-wallet';

export const paymentRoutes: Routes = [
  { path: '', component: PaymentHome },
  { path: 'wallet', component: MyWallet },
  { path: 'tours/:id', component: TourOffer },
  { path: 'cart', component: MyCart },
  { path: 'discounted-tours', component: DiscountedTours },
  { path: 'users', component: UserWallets },
  { path: 'discounts', component: MyDiscounts },
  { path: 'safe-purchase', component: MySafePurchaseTours },
  { path: 'safe-purchases/:tourId', component: SafePurchase },
  { path: 'sales-analytics', component: MySales },
];
