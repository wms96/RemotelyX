import { ActivityItem } from '../types';

interface Props {
  items: ActivityItem[];
}

export function ActivityFeed({ items }: Props) {
  if (items.length === 0) return null;

  return (
    <div className="recent-activity">
      <div className="activity-header">RECENT ACTIVITY</div>
      {items.map((activity, idx) => (
        <div key={idx} className={`activity-item ${activity.type}`}>
          <span>{activity.message}</span>
        </div>
      ))}
    </div>
  );
}
