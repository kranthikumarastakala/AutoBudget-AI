import { create } from 'zustand';
import { User, BankAccount, Transaction, SpendingPredictionDto } from './types';

interface AuthStore {
  token: string | null;
  user: User | null;
  isAuthenticated: boolean;
  accounts: BankAccount[];
  transactions: Transaction[];
  prediction: SpendingPredictionDto | null;
  login: (token: string, user: User) => void;
  logout: () => void;
  setUser: (user: User) => void;
  setAccounts: (accounts: BankAccount[]) => void;
  setTransactions: (transactions: Transaction[]) => void;
  setPrediction: (prediction: SpendingPredictionDto | null) => void;
}

export const useAuthStore = create<AuthStore>((set) => ({
  token: typeof window !== 'undefined' ? localStorage.getItem('authToken') : null,
  user: null,
  isAuthenticated: typeof window !== 'undefined' ? !!localStorage.getItem('authToken') : false,
  accounts: [],
  transactions: [],
  prediction: null,
  login: (token, user) => {
    if (typeof window !== 'undefined') {
      localStorage.setItem('authToken', token);
    }
    set({ token, user, isAuthenticated: true });
  },
  logout: () => {
    if (typeof window !== 'undefined') {
      localStorage.removeItem('authToken');
    }
    set({ token: null, user: null, isAuthenticated: false, accounts: [], transactions: [], prediction: null });
  },
  setUser: (user) => set({ user }),
  setAccounts: (accounts) => set({ accounts }),
  setTransactions: (transactions) => set({ transactions }),
  setPrediction: (prediction) => set({ prediction }),
}));
