import { apiClient } from './apiClient';

export async function getPlaidLinkToken(): Promise<string> {
  try {
    const response = await apiClient.post('/plaid/create-link-token', {});
    if (!response.data.linkToken) {
      throw new Error('No link token in response');
    }
    return response.data.linkToken;
  } catch (error: any) {
    console.error('Failed to get Plaid link token:', error);
    throw new Error(error.response?.data?.error || 'Failed to initialize Plaid');
  }
}

export async function exchangePlaidToken(publicToken: string, metadata: any): Promise<any> {
  try {
    const response = await apiClient.post('/plaid/exchange-token', {
      publicToken,
      accountId: metadata.account_id,
      accountName: metadata.accounts[0]?.name || 'Bank Account',
    });
    return response.data;
  } catch (error: any) {
    console.error('Failed to exchange Plaid token:', error);
    throw new Error(error.response?.data?.error || 'Failed to link bank account');
  }
}
