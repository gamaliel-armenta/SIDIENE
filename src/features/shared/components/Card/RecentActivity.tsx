import styles from '../../../dashboard/pages/Dashboard.module.css';

interface RecentActivityProps {
  activities: Array<{ id: number; studentName: string; incidentType: string; date: string }>;
}

const RecentActivity = ({ activities }: RecentActivityProps) => {
  return (
    <div className={styles.recentSection}>
      <h3>📌 Actividad Reciente</h3>
      <ul className={styles.activityList}>
        {activities.map((act) => (
          <li key={act.id} className={styles.activityItem}>
            <span className={styles.activityDate}>{act.date}</span>
            <span className={styles.activityDesc}>
              {act.studentName} - {act.incidentType}
            </span>
          </li>
        ))}
      </ul>
    </div>
  );
};

export default RecentActivity;