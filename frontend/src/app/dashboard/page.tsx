'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { apiClient } from '@/lib/apiClient';
import { useAuthStore } from '@/lib/store';
import { BankAccount, Transaction, SpendingPredictionDto } from '@/lib/types';
import AddBankAccountModal from '@/components/AddBankAccountModal';

export default function Dashboard() {
  const router = useRouter();
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated);
  const logout = useAuthStore((state) => state.logout);
  const user = useAuthStore((state) => state.user);

  const [accounts, setAccounts] = useState<BankAccount[]>([]);
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [prediction, setPrediction] = useState<SpendingPredictionDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [totalBalance, setTotalBalance] = useState(0);
  const [showAddAccountModal, setShowAddAccountModal] = useState(false);

  useEffect(() => {
    if (!isAuthenticated) {
      router.push('/login');
      return;
    }
    fetchDashboardData();
  }, [isAuthenticated, router]);

  const fetchDashboardData = async () => {
    try {
      setLoading(true);
      const [accountsRes, transactionsRes, predictionRes] = await Promise.allSettled([
        apiClient.get('/bankaccounts'),
        apiClient.get('/transactions'),
        apiClient.get('/insights/prediction?daysToAnalyze=30'),
      ]);

      if (accountsRes.status === 'fulfilled') {
        const accountsData = accountsRes.value.data;
        setAccounts(accountsData);
        const total = accountsData.reduce((sum: number, acc: BankAccount) => sum + acc.balance, 0);
        setTotalBalance(total);
      }

      if (transactionsRes.status === 'fulfilled') {
        const transactionsData = transactionsRes.value.data;
        setTransactions(transactionsData.slice(0, 10));
      }

      if (predictionRes.status === 'fulfilled') {
        setPrediction(predictionRes.value.data);
      }
    } catch (error) {
      console.error('Failed to fetch dashboard data:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleAddAccountSuccess = () => {
    // Refresh dashboard data after adding account
    fetchDashboardData();
  };

  const handleLogout = () => {
    logout();
    router.push('/login');
  };

  if (loading) {
    return (
      <main className="min-h-screen bg-gray-50">
        <nav className="bg-white shadow">
          <div className="max-w-7xl mx-auto px-4 py-4 flex justify-between items-center">
            <h1 className="text-2xl font-bold text-blue-600">AutoBudget AI</h1>
          </div>
        </nav>
        <div className="text-center py-12">
          <p className="text-gray-600">Loading...</p>
        </div>
      </main>
    );
  }

  return (
    <main className="min-h-screen bg-gray-50">
      <nav className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 py-4 flex justify-between items-center">
          <Link href="/">
            <h1 className="text-2xl font-bold text-blue-600 cursor-pointer">AutoBudget AI</h1>
          </Link>
          <div className="flex gap-4 items-center">
            <span className="text-gray-600">{user?.email}</span>
            <button
              onClick={handleLogout}
              className="text-gray-600 hover:text-gray-900 font-medium"
            >
              Logout
            </button>
          </div>
        </div>
      </nav>

      <div className="max-w-7xl mx-auto px-4 py-8">
        <h2 className="text-3xl font-bold text-gray-900 mb-8">Dashboard</h2>

        {/* Total Balance Card */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
          <div className="bg-gradient-to-br from-blue-500 to-blue-600 rounded-lg shadow-lg p-8 text-white">
            <p className="text-blue-100 text-sm font-medium">Total Balance</p>
            <h3 className="text-4xl font-bold mt-2">${totalBalance.toFixed(2)}</h3>
            <p className="text-blue-100 text-sm mt-4">{accounts.length} account(s)</p>
          </div>

          {/* Spending Prediction Card */}
          {prediction && (
            <div className="bg-gradient-to-br from-amber-50 to-orange-50 rounded-lg shadow-lg p-8 border border-orange-200">
              <p className="text-orange-700 text-sm font-medium">Spending Forecast</p>
              <h3 className="text-3xl font-bold text-orange-600 mt-2">{prediction.daysLeft} days</h3>
              <p className="text-gray-700 text-sm mt-4">{prediction.message}</p>
              <div className="mt-4 text-xs text-gray-600">
                <p>Daily avg: ${prediction.averageDailySpending.toFixed(2)}</p>
                <p>{prediction.daysAnalyzed} days analyzed</p>
              </div>
            </div>
          )}

          {/* Average Daily Spending */}
          {prediction && (
            <div className="bg-gradient-to-br from-emerald-50 to-green-50 rounded-lg shadow-lg p-8 border border-green-200">
              <p className="text-green-700 text-sm font-medium">Avg Daily Spending</p>
              <h3 className="text-3xl font-bold text-green-600 mt-2">${prediction.averageDailySpending.toFixed(2)}</h3>
              <p className="text-gray-700 text-sm mt-4">Based on {prediction.transactionsAnalyzed} transactions</p>
            </div>
          )}
        </div>

        {/* Bank Accounts */}
        <div className="mb-8">
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-xl font-bold text-gray-900">Bank Accounts</h3>
            <button
              onClick={() => setShowAddAccountModal(true)}
              className="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded-lg transition text-sm"
            >
              + Add Account
            </button>
          </div>
          {accounts.length === 0 ? (
            <div className="bg-white rounded-lg shadow p-8 text-center">
              <p className="text-gray-600 mb-4">No bank accounts connected yet.</p>
              <button
                onClick={() => setShowAddAccountModal(true)}
                className="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-6 rounded-lg transition text-sm"
              >
                Add Your First Account
              </button>
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {accounts.map((account) => (
                <div key={account.id} className="bg-white rounded-lg shadow p-6 hover:shadow-lg transition">
                  <h4 className="text-lg font-semibold text-gray-900">{account.accountName}</h4>
                  <p className="text-gray-600 text-sm">{account.bankName}</p>
                  <div className="mt-4 pt-4 border-t border-gray-200">
                    <p className="text-3xl font-bold text-blue-600">${account.balance.toFixed(2)}</p>
                    <p className="text-gray-600 text-xs mt-2">Account: ••••{account.accountNumber.slice(-4)}</p>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* Recent Transactions */}
        <div>
          <h3 className="text-xl font-bold text-gray-900 mb-4">Recent Transactions</h3>
          {transactions.length === 0 ? (
            <div className="bg-white rounded-lg shadow p-8 text-center">
              <p className="text-gray-600">No transactions yet.</p>
            </div>
          ) : (
            <div className="bg-white rounded-lg shadow overflow-hidden">
              <table className="w-full">
                <thead className="bg-gray-50 border-b border-gray-200">
                  <tr>
                    <th className="px-6 py-3 text-left text-sm font-semibold text-gray-900">Description</th>
                    <th className="px-6 py-3 text-left text-sm font-semibold text-gray-900">Category</th>
                    <th className="px-6 py-3 text-left text-sm font-semibold text-gray-900">Merchant</th>
                    <th className="px-6 py-3 text-right text-sm font-semibold text-gray-900">Amount</th>
                    <th className="px-6 py-3 text-left text-sm font-semibold text-gray-900">Date</th>
                  </tr>
                </thead>
                <tbody>
                  {transactions.map((transaction) => (
                    <tr key={transaction.id} className="border-b border-gray-200 hover:bg-gray-50">
                      <td className="px-6 py-4 text-sm text-gray-900">{transaction.description}</td>
                      <td className="px-6 py-4 text-sm">
                        <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                          {transaction.category}
                        </span>
                      </td>
                      <td className="px-6 py-4 text-sm text-gray-600">{transaction.merchant}</td>
                      <td className="px-6 py-4 text-sm text-right font-semibold text-gray-900">${transaction.amount.toFixed(2)}</td>
                      <td className="px-6 py-4 text-sm text-gray-600">
                        {new Date(transaction.transactionDate).toLocaleDateString()}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>

      <AddBankAccountModal
        isOpen={showAddAccountModal}
        onClose={() => setShowAddAccountModal(false)}
        onSuccess={handleAddAccountSuccess}
      />
    </main>
  );
}
