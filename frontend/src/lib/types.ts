export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  lastLoginAt: Date;
}

export interface BankAccount {
  id: string;
  accountName: string;
  accountNumber: string;
  bankName: string;
  balance: number;
  isActive: boolean;
}

export interface Transaction {
  id: string;
  description: string;
  amount: number;
  transactionDate: Date;
  category: string;
  merchant: string;
  status: string;
}

export interface Budget {
  id: string;
  category: string;
  limitAmount: number;
  currentSpending: number;
  frequency: string;
  isActive: boolean;
}

export interface SpendingInsight {
  id: string;
  title: string;
  description: string;
  category: string;
  amount: number;
  insightType: string;
  recommendedAction?: string;
}

export interface SpendingPredictionDto {
  averageDailySpending: number;
  currentBalance: number;
  daysLeft: number;
  message: string;
  transactionsAnalyzed: number;
  daysAnalyzed: number;
}
