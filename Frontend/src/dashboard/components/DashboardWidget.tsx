import '../dashboard.css';
import { useDashboard } from '../hooks/useDashboard';
import { useSignalR } from '../hooks/useSignalR';
import { useOpenPosition } from '../hooks/useOpenPosition';
import { useClosePosition } from '../hooks/useClosePosition';
import { DashboardStats } from './DashboardStats';
import { ActivityFeed } from './ActivityFeed';

interface Props {
  accountId: number;
}

export default function DashboardWidget({ accountId }: Props) {
  const { data, loading, error, refetch } = useDashboard(accountId);
  const { openPosition, loading: opening } = useOpenPosition();
  const { closePosition, loading: closing } = useClosePosition();

  const { isConnected, recentActivity } = useSignalR({
    accountId,
    onPositionChange: refetch,
  });

  const handleOpenPosition = async () => {
    await openPosition(1, 'AAPL');
  };

  const handleClosePosition = async () => {
    await closePosition(7, 85);
  };

  if (loading) return <div className="dashboard loading">Loading...</div>;

  if (error) {
    return (
      <div className="dashboard error">
        <span>{error}</span>
        <button className="retry-btn" onClick={refetch}>
          Retry
        </button>
      </div>
    );
  }

  if (!data) return null;

  return (
    <div className="dashboard">
      <div className="dashboard-header">
        <h1>ACCOUNT DASHBOARD</h1>
        <span className={`live-indicator ${isConnected ? 'connected' : ''}`}>
          {isConnected ? '● Live' : '○ Connecting...'}
        </span>
      </div>

      <button 
        className="send-open-btn" 
        onClick={handleOpenPosition}
        disabled={opening || !data}
      >
        {opening ? 'Opening...' : 'Demo: Open AAPL'}
      </button>

      <button 
        className="send-close-btn" 
        onClick={handleClosePosition}
        disabled={closing || !data}
      >
        {closing ? 'Closing...' : 'Demo: Close Position 7'}
      </button>

      <DashboardStats data={data} />
      <ActivityFeed items={recentActivity} />
    </div>
  );
}
