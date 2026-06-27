import styles from '../../../dashboard/pages/Dashboard.module.css';

interface PendingTasksProps {
  tasks: Array<{ id: number; description: string; dueDate: string }>;
}

const PendingTasks = ({ tasks }: PendingTasksProps) => {
  return (
    <div className={styles.pendingSection}>
      <h3>⏰ Pendientes</h3>
      <ul className={styles.taskList}>
        {tasks.map((task) => (
          <li key={task.id} className={styles.taskItem}>
            <span className={styles.taskDesc}>{task.description}</span>
            <span className={styles.taskDate}>📅 {task.dueDate}</span>
          </li>
        ))}
      </ul>
    </div>
  );
};

export default PendingTasks;