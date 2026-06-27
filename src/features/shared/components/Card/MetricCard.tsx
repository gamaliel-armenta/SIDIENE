import { motion } from 'framer-motion';
import styles from '../../../dashboard/pages/Dashboard.module.css';

interface MetricsCardsProps {
  metrics: {
    totalStudents: number;
    totalIncidents: number;
    pendingAgreements: number;
    pendingIncidents: number;
  };
}

const MetricsCards = ({ metrics }: MetricsCardsProps) => {
  const cards = [
    { title: 'Estudiantes', value: metrics.totalStudents, icon: '👨‍🎓', color: 'var(--primary)' },
    { title: 'Incidencias Totales', value: metrics.totalIncidents, icon: '⚠️', color: 'var(--secondary)' },
    { title: 'Incidencias Pendientes', value: metrics.pendingIncidents, icon: '⏳', color: 'var(--accent2)' },
    { title: 'Acuerdos Abiertos', value: metrics.pendingAgreements, icon: '📝', color: 'var(--accent)' },
  ];

  return (
    <div className={styles.metricsGrid}>
      {cards.map((card, idx) => (
        <motion.div
          key={card.title}
          className={styles.metricCard}
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: idx * 0.1 }}
          style={{ borderTopColor: card.color }}
        >
          <div className={styles.metricIcon}>{card.icon}</div>
          <div className={styles.metricInfo}>
            <h3>{card.title}</h3>
            <p className={styles.metricValue}>{card.value}</p>
          </div>
        </motion.div>
      ))}
    </div>
  );
};

export default MetricsCards;