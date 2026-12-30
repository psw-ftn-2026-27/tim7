export interface TransactionDto {
  amount: number;
  createdAt: string;
  administratorId: string | null;
  administratorName: string | null;
  isReversed: boolean;
  kind: 'Deposit' | 'Purchase' | 'Earning';
  entityId: string | null;
}

export interface SafePurchaseOfferDto {
  isAvailable: boolean;
  exists: boolean;
  minimumPrice: number | null;
  deadlineInDays: number;
}

export interface TourOfferDto {
  name: string;
  price: number | null;
  availableBalance: number;
  discountedPrice: number | null;
  discountEnd: string | null;
  safePurchase: SafePurchaseOfferDto;
}

export interface CartItemDto {
  entityId: string;
  name: string;
  originalPrice: number;
  discountedPrice: number | null;
}

export interface CartDto {
  items: CartItemDto[];
  totalPrice: number;
}

export interface ReservationDto {
  tourId: string;
  tourName: string | null;
  amount: number;
}

export interface WalletDto {
  balance: number;
  availableBalance: number;
  reservations: ReservationDto[];
  transactions: TransactionDto[];
}

export interface UserBalanceDto {
  userId: string;
  email: string;
  name: string;
  balance: number;
}

export interface DepositDto {
  amount: number;
}

export interface UserDepositDto {
  id: string;
  amount: number;
  createdAt: string;
  administratorId: string;
  administratorName: string | null;
  isReversed: boolean;
}

export interface RequestTopUpDto {
  amount: number;
  tourId: string | null;
}

export interface TopUpRequestDto {
  id: string;
  amount: number;
  tourName: string | null;
  createdAt: string;
  status: 'Pending' | 'Withdrawn' | 'Approved' | 'Rejected';
  rejectionReason: string | null;
  isDepositReversed: boolean;
}

export interface PendingTopUpRequestDto {
  id: string;
  userId: string;
  userName: string | null;
  amount: number;
  tourName: string | null;
  createdAt: string;
}

export interface RejectRequestDto {
  reason: string;
}

export interface DiscountedProductDto {
  entityId: string;
  kind: 'Tour' | 'TreasureHunt';
  name: string;
}

export interface DiscountDto {
  id: string;
  products: DiscountedProductDto[];
  percentage: number;
  start: string;
  end: string;
  status: 'Scheduled' | 'Active' | 'Ended';
}

export interface ProductForSaleDto {
  entityId: string;
  kind: 'Tour' | 'TreasureHunt';
  name: string;
  price: number;
}

export interface DiscountInputDto {
  productIds: string[];
  percentage: number;
  start: string;
  end: string;
}

export interface DiscountedTourDto {
  tourId: string;
  name: string;
  percentage: number;
  originalPrice: number;
  discountedPrice: number;
}

export interface SalesPeriodDto {
  start: string;
  end: string;
  purchaseCount: number;
}

export interface DiscountStatisticsDto {
  products: DiscountedProductDto[];
  during: SalesPeriodDto;
  before: SalesPeriodDto;
}

export interface SafePurchaseTourDto {
  tourId: string;
  name: string;
  price: number;
  isEnabled: boolean;
}

export interface SafePurchaseToursDto {
  minimumPricePercentage: number;
  deadlineInDays: number;
  tours: SafePurchaseTourDto[];
}

export interface PricePointDto {
  completedKeyPoints: number;
  price: number;
  refund: number;
}

export interface SafePurchaseProgressDto {
  completedKeyPoints: number;
  currentPrice: number;
  currentRefund: number;
  pricePath: PricePointDto[];
}

export interface SafePurchaseOutcomeDto {
  kind: 'Abandoned' | 'Completed' | 'Expired';
  concludedAt: string;
  finalPrice: number;
  refund: number;
}

export interface SafePurchaseDto {
  tourId: string;
  tourName: string;
  fullPrice: number;
  minimumPrice: number;
  deadline: string;
  progress: SafePurchaseProgressDto | null;
  outcome: SafePurchaseOutcomeDto | null;
}

export interface ExpiringSafePurchaseDto {
  tourId: string;
  tourName: string;
  deadline: string;
  missingKeyPoints: number;
  amountToLose: number;
}

export interface AuthorProductDto {
  entityId: string;
  name: string;
  isForSale: boolean;
}

export interface WeeklyRevenueDto {
  start: string;
  end: string;
  revenue: number;
}

export interface SalesAnalyticsDto {
  saleCount: number;
  revenue: number;
  buyerCount: number;
  averagePrice: number | null;
  discountShare: number | null;
  weeklyRevenues: WeeklyRevenueDto[];
}

export interface LeastSoldProductDto {
  entityId: string;
  name: string;
  saleCount: number;
  hasDiscount: boolean;
}

export interface SuggestedProductDto {
  entityId: string;
  name: string;
  originalPrice: number;
  discountedPrice: number;
}

export interface PromotionSuggestionDto {
  leastSoldProducts: LeastSoldProductDto[];
  suggestedProducts: SuggestedProductDto[];
  percentage: number;
  lengthInDays: number;
  noSuggestionReason: 'NothingForSale' | 'AllProductsDiscounted' | null;
}

export interface AcceptPromotionDto {
  productIds: string[];
}
