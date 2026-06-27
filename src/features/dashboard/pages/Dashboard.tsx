// src/features/dashboard/pages/Dashboard.tsx
import { motion } from 'framer-motion';
import Sidebar from '../../shared/components/Sidebar/Sidebar';
import MetricsCards from '../../shared/components/Card/MetricCard';
import RecentActivity from '../../shared/components/Card/RecentActivity';
import PendingTasks from '../../shared/components/Card/PendingTasks';
// import { useDashboardData } from '../hooks/useDashboardData'; // (Comentado, pero lo mantienes)
import styles from './Dashboard.module.css';

const Dashboard = () => {
  // Datos mock (estáticos) mientras no uses el hook real
  const metrics = {
    totalStudents: 156,
    totalIncidents: 42,
    pendingAgreements: 8,
    pendingIncidents: 12,
  };

  const recentActivities = [
    { id: 1, studentName: 'Juan Pérez', incidentType: 'Falta de respeto', date: '12/05/2025' },
    { id: 2, studentName: 'Ana López', incidentType: 'Tarea no entregada', date: '11/05/2025' },
    { id: 3, studentName: 'Carlos Ruiz', incidentType: 'Uso de celular', date: '10/05/2025' },
    { id: 4, studentName: 'María Gómez', incidentType: 'Agresión verbal', date: '09/05/2025' },
  ];

  const pendingTasks = [
    { id: 1, description: 'Reunión con padres de Juan Pérez', dueDate: '15/05/2025' },
    { id: 2, description: 'Enviar reporte a Trabajo Social', dueDate: '16/05/2025' },
    { id: 3, description: 'Actualizar acuerdo de Ana López', dueDate: '18/05/2025' },
  ];

  const loading = false;
  const error = null;

  // Si quisieras usar el hook real más adelante, solo descomenta y reemplaza los mocks
  // const { metrics, recentActivities, pendingTasks, loading, error } = useDashboardData();

  if (loading) {
    return (
      <div className={styles.loadingContainer}>
        <div className={styles.spinner}></div>
        <p>Cargando panel...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className={styles.errorContainer}>
        <p>❌ Error: {error}</p>
        <button onClick={() => window.location.reload()}>Reintentar</button>
      </div>
    );
  }

  return (
    <div className={styles.dashboardContainer}>
      <Sidebar />
      <main className={styles.mainContent}>
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          transition={{ duration: 0.4 }}
        >
          <h1 className={styles.pageTitle}>Panel de Control</h1>
          <MetricsCards metrics={metrics} />
          <div className={styles.bottomGrid}>
            <RecentActivity activities={recentActivities} />
            <PendingTasks tasks={pendingTasks} />
          </div>
        </motion.div>
      </main>
    </div>
  );
};

export default Dashboard;