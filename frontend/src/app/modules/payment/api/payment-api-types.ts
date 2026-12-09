export interface TransactionDto {
  amount: number;
  createdAt: string;
  administratorId: string | null;
  administratorName: string | null;
  isReversed: boolean;
  kind: 'Deposit' | 'Purchase' | 'Earning';
  entityId: string | null;
}

export interface TourOfferDto {
  name: string;
  price: number | null;
  balance: number;
}

export interface CartItemDto {
  entityId: string;
  name: string;
  price: number;
}

export interface CartDto {
  items: CartItemDto[];
  totalPrice: number;
}

export interface WalletDto {
  balance: number;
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
