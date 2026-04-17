import { useState, useEffect, useRef } from 'react';
import * as signalR from '@microsoft/signalr';
import { ActivityItem, PositionEvent } from '../types';

const API_BASE = import.meta.env.VITE_API_BASE ?? '';
const MAX_ACTIVITY_ITEMS = 20;

interface UseSignalROptions {
  accountId: number;
  onPositionChange: () => void;
}

export function useSignalR({ accountId, onPositionChange }: UseSignalROptions) {
  const [isConnected, setIsConnected] = useState(false);
  const [recentActivity, setRecentActivity] = useState<ActivityItem[]>([]);
  const connectionRef = useRef<signalR.HubConnection | null>(null);

  const pushActivity = (item: ActivityItem) =>
    setRecentActivity(prev => [item, ...prev.slice(0, MAX_ACTIVITY_ITEMS - 1)]);

  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${API_BASE}/hubs/dashboard`, { withCredentials: false })
      .withAutomaticReconnect([0, 1000, 5000, 10000])
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    connectionRef.current = connection;

    connection.on('PositionOpened', (event: PositionEvent) => {
      pushActivity({ type: 'opened', message: `Position Opened: ${event.symbol}` });
      onPositionChange();
    });

    connection.on('PositionClosed', (event: PositionEvent) => {
      const pnlStr =
        event.pnl !== undefined
          ? ` ${event.pnl >= 0 ? '+' : ''}$${event.pnl.toFixed(2)}`
          : '';
      pushActivity({ type: 'closed', message: `Position Closed: ${event.symbol}${pnlStr}` });
      onPositionChange();
    });

    connection.onclose(() => setIsConnected(false));
    connection.onreconnecting(() => setIsConnected(false));
    connection.onreconnected(() => {
      setIsConnected(true);
      connection.invoke('JoinAccountGroup', accountId).catch(console.error);
    });

    connection
      .start()
      .then(() => {
        setIsConnected(true);
        return connection.invoke('JoinAccountGroup', accountId);
      })
      .catch(err => console.error('SignalR connection failed:', err));

    return () => {
      const conn = connectionRef.current;
      if (!conn) return;
      conn
        .invoke('LeaveAccountGroup', accountId)
        .catch(() => {})
        .finally(() => conn.stop().catch(() => {}));
    };
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [accountId]); // onPositionChange excluded intentionally — stable via useCallback in parent

  return { isConnected, recentActivity };
}
