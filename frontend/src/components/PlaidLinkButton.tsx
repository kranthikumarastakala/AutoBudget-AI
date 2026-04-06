'use client';

import { useCallback, useEffect, useState } from 'react';
import { usePlaidLink } from 'react-plaid-link';
import { getPlaidLinkToken, exchangePlaidToken } from '@/lib/plaidService';

interface PlaidLinkButtonProps {
  onSuccess: () => void;
  onError: (error: string) => void;
}

export default function PlaidLinkButton({ onSuccess, onError }: PlaidLinkButtonProps) {
  const [token, setToken] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchToken = async () => {
      try {
        setIsLoading(true);
        const linkToken = await getPlaidLinkToken();
        setToken(linkToken);
      } catch (err: any) {
        onError(err.message || 'Failed to initialize Plaid');
      } finally {
        setIsLoading(false);
      }
    };

    fetchToken();
  }, [onError]);

  const onPlaidSuccess = useCallback(
    async (publicToken: string, metadata: any) => {
      try {
        await exchangePlaidToken(publicToken, metadata);
        onSuccess();
      } catch (err: any) {
        onError(err.message || 'Failed to link bank account');
      }
    },
    [onSuccess, onError]
  );

  const onPlaidExit = useCallback(
    (error: any, _metadata: any) => {
      if (error) {
        onError(error.display_message || 'Plaid connection cancelled');
      }
    },
    [onError]
  );

  const { open, ready } = usePlaidLink({
    token: token || '',
    onSuccess: onPlaidSuccess,
    onExit: onPlaidExit,
  });

  return (
    <button
      onClick={() => open()}
      disabled={!ready || !token || isLoading}
      className="w-full bg-blue-600 hover:bg-blue-700 disabled:bg-blue-400 text-white font-bold py-2 px-4 rounded-lg transition text-sm"
    >
      {isLoading ? 'Initializing...' : !token ? 'Loading...' : 'Connect Bank Account'}
    </button>
  );
}
