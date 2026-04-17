import { useState, useCallback, useRef, useEffect } from 'react';
import { DashboardData } from '../types';

const API_BASE = import.meta.env.VITE_API_BASE ?? '';

export function useDashboard(accountId: number) {
  const [data, setData] = useState<DashboardData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const abortRef = useRef<AbortController | null>(null);

  const fetchDashboard = useCallback(async () => {
    abortRef.current?.abort();
    const controller = new AbortController();
    abortRef.current = controller;

    try {
      setLoading(true);
      const response = await fetch(
        `${API_BASE}/api/account/${accountId}/dashboard`,
        { signal: controller.signal }
      );

      if (!response.ok) throw new Error(`Failed to fetch dashboard (${response.status})`);

      const result = await response.json();

      setData({
        runningBots: result.runningBots,
        totalBots: result.totalBots,
        openPositions: result.openPositions,
        todayPnL: Number(result.todayPnL),
        wins: result.wins,
        losses: result.losses,
        lastClosedPosition: result.lastClosedPosition
          ? {
              symbol: result.lastClosedPosition.symbol,
              botName: result.lastClosedPosition.botName,
              PnL: Number(result.lastClosedPosition.pnl ?? result.lastClosedPosition.PnL ?? 0),
              closedAt: result.lastClosedPosition.closedAt,
            }
          : null,
      });
      setError(null);
    } catch (err) {
      if ((err as Error).name === 'AbortError') return;
      setError(err instanceof Error ? err.message : 'Unknown error');
    } finally {
      setLoading(false);
    }
  }, [accountId]);

  useEffect(() => {
    fetchDashboard();
    return () => abortRef.current?.abort();
  }, [fetchDashboard]);

  return { data, loading, error, refetch: fetchDashboard };
}
