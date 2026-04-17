export interface LastClosedPosition {
  symbol: string;
  botName: string;
  PnL: number;
  closedAt: string;
}

export interface DashboardData {
  runningBots: number;
  totalBots: number;
  openPositions: number;
  todayPnL: number;
  wins: number;
  losses: number;
  lastClosedPosition: LastClosedPosition | null;
}

export interface PositionEvent {
  symbol: string;
  botName: string;
  pnl?: number;
}

export interface ActivityItem {
  type: 'opened' | 'closed';
  message: string;
}
