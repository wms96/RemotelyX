import { useState, useCallback } from 'react';

const API_BASE = import.meta.env.VITE_API_BASE ?? '';

export function useOpenPosition() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const openPosition = useCallback(async (accountBotId: number, symbol: string) => {
    setLoading(true);
    setError(null);

    try {
      const response = await fetch(`${API_BASE}/api/position/open`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ accountBotId, symbol }),
      });

      if (!response.ok) {
        throw new Error(`Failed to open position (${response.status})`);
      }

      return await response.json();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error');
      throw err;
    } finally {
      setLoading(false);
    }
  }, []);

  return { openPosition, loading, error };
}