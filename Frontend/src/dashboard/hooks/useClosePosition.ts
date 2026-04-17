import { useState, useCallback } from 'react';

const API_BASE = import.meta.env.VITE_API_BASE ?? '';

export function useClosePosition() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const closePosition = useCallback(async (positionId: number, pnl: number) => {
    setLoading(true);
    setError(null);

    try {
      const response = await fetch(`${API_BASE}/api/position/close/${positionId}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ pnl }),
      });

      if (!response.ok) {
        throw new Error(`Failed to close position (${response.status})`);
      }

      return await response.json();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error');
      throw err;
    } finally {
      setLoading(false);
    }
  }, []);

  return { closePosition, loading, error };
}