'use client';

import { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuthStore } from '@/lib/store';

export default function Home() {
  const router = useRouter();
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated);

  useEffect(() => {
    if (isAuthenticated) {
      router.push('/dashboard');
    }
  }, [isAuthenticated, router]);

  return (
    <main className="flex min-h-screen flex-col items-center justify-center p-4 bg-gradient-to-br from-blue-50 to-indigo-100">
      <div className="text-center max-w-2xl">
        <h1 className="text-5xl font-bold text-gray-900 mb-4">
          AutoBudget AI
        </h1>
        <p className="text-xl text-gray-700 mb-8">
          Smart Money Manager - No Manual Entry Required
        </p>
        <p className="text-gray-600 mb-12">
          Automatically track spending, get AI-powered insights, and take control of your finances effortlessly.
        </p>
        <Link href="/login">
          <button className="bg-blue-600 hover:bg-blue-700 active:bg-blue-800 text-white font-bold py-3 px-8 rounded-lg transition transform hover:scale-105">
            Get Started
          </button>
        </Link>
      </div>
    </main>
  );
}
