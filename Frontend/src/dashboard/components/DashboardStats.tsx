import { DashboardData } from '../types';
import { formatPnL, formatRelativeTime } from '../utils';

interface Props {
  data: DashboardData;
}

export function DashboardStats({ data }: Props) {
  const pnlClass = data.todayPnL >= 0 ? 'positive' : 'negative';

  return (
    <>
      <div className="dashboard-stats">
        <div className="stat-row">
          <span className="stat-label">Bots</span>
          <span className="stat-value">
            {data.runningBots} Running / {data.totalBots} Total
          </span>
        </div>

        <div className="stat-row">
          <span className="stat-label">Open Positions</span>
          <span className="stat-value">{data.openPositions}</span>
        </div>

        <div className="stat-row">
          <span className="stat-label">Today</span>
          <span className={`stat-value ${pnlClass}`}>
            {formatPnL(data.todayPnL)} ({data.wins}W / {data.losses}L)
          </span>
        </div>
      </div>

      {data.lastClosedPosition && (
        <div className="last-activity">
          <div className="activity-header">LAST ACTIVITY</div>
          <div className="activity-item">
            <span>
              Position Closed: {data.lastClosedPosition.symbol}{' '}
              {formatPnL(data.lastClosedPosition.PnL)}
            </span>
            <span className="activity-time">
              {formatRelativeTime(data.lastClosedPosition.closedAt)}
            </span>
          </div>
          <div className="activity-item">
            <span>{data.lastClosedPosition.botName}</span>
          </div>
        </div>
      )}
    </>
  );
}
