// src/features/canalizaciones/pages/ChannelStatus.tsx
import { useState, useEffect } from 'react';
import { useCanalizaciones } from '../hooks/useCanalizaciones';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Canalizaciones.module.css';

const ChannelStatus = () => {
  const { canalizaciones, loading, error, fetchAll } = useCanalizaciones();
  const [alert, setAlert] = useState<any>(null);

  useEffect(() => {
    // Cargar todas las canalizaciones sin filtros
    fetchAll({});
  }, [fetchAll]);

  useEffect(() => {
    if (error) setAlert({ message: error, type: 'error' });
  }, [error]);

  // Calcular estadísticas
  const total = canalizaciones.length;
  const pendientes = canalizaciones.filter(c => c.estatus === 'PENDIENTE').length;
  const atendidos = canalizaciones.filter(c => c.estatus === 'ATENDIDO').length;
  const cerrados = canalizaciones.filter(c => c.estatus === 'CERRADO').length;

  const prioridadAlta = canalizaciones.filter(c => c.prioridad === 'ALTA').length;
  const prioridadMedia = canalizaciones.filter(c => c.prioridad === 'MEDIA').length;
  const prioridadBaja = canalizaciones.filter(c => c.prioridad === 'BAJA').length;

  // Agrupar por área destino
  const areasMap = new Map<string, number>();
  canalizaciones.forEach(c => {
    areasMap.set(c.area_destino, (areasMap.get(c.area_destino) || 0) + 1);
  });
  const areasStats = Array.from(areasMap.entries()).map(([area, count]) => ({ area, count }));

  // Últimas 5 canalizaciones
  const ultimas = [...canalizaciones]
    .sort((a, b) => new Date(b.fecha_solicitud).getTime() - new Date(a.fecha_solicitud).getTime())
    .slice(0, 5);

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Estado General de Canalizaciones</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}

      {loading && <div className={styles.loading}>Cargando estadísticas...</div>}

      {!loading && (
        <>
          {/* Tarjetas de métricas principales */}
          <div className={styles.statsGrid}>
            <div className={styles.statCard}>
              <div className={styles.statValue}>{total}</div>
              <div className={styles.statLabel}>Total Canalizaciones</div>
            </div>
            <div className={styles.statCard}>
              <div className={styles.statValue}>{pendientes}</div>
              <div className={styles.statLabel}>Pendientes</div>
            </div>
            <div className={styles.statCard}>
              <div className={styles.statValue}>{atendidos}</div>
              <div className={styles.statLabel}>Atendidas</div>
            </div>
            <div className={styles.statCard}>
              <div className={styles.statValue}>{cerrados}</div>
              <div className={styles.statLabel}>Cerradas</div>
            </div>
          </div>

          {/* Prioridades */}
          <div className={styles.statsRow}>
            <div className={styles.sectionCard}>
              <h3>Prioridad</h3>
              <div className={styles.priorityBars}>
                <div className={styles.priorityItem}>
                  <span>ALTA</span>
                  <div className={styles.barBg}>
                    <div className={styles.barFill} style={{ width: `${(prioridadAlta / total) * 100}%`, backgroundColor: '#dc2626' }} />
                  </div>
                  <span>{prioridadAlta}</span>
                </div>
                <div className={styles.priorityItem}>
                  <span>MEDIA</span>
                  <div className={styles.barBg}>
                    <div className={styles.barFill} style={{ width: `${(prioridadMedia / total) * 100}%`, backgroundColor: '#f59e0b' }} />
                  </div>
                  <span>{prioridadMedia}</span>
                </div>
                <div className={styles.priorityItem}>
                  <span>BAJA</span>
                  <div className={styles.barBg}>
                    <div className={styles.barFill} style={{ width: `${(prioridadBaja / total) * 100}%`, backgroundColor: '#10b981' }} />
                  </div>
                  <span>{prioridadBaja}</span>
                </div>
              </div>
            </div>

            {/* Áreas destino */}
            <div className={styles.sectionCard}>
              <h3>Por Área Destino</h3>
              <ul className={styles.areaList}>
                {areasStats.map(({ area, count }) => (
                  <li key={area}>
                    <span>{area}</span>
                    <span>{count}</span>
                  </li>
                ))}
              </ul>
            </div>
          </div>

          {/* Últimas canalizaciones */}
          <div className={styles.sectionCard}>
            <h3>Últimas Canalizaciones</h3>
            <table className={styles.recentTable}>
              <thead>
                <tr>
                  <th>Fecha</th>
                  <th>Estudiante</th>
                  <th>Área</th>
                  <th>Estatus</th>
                  <th>Prioridad</th>
                </tr>
              </thead>
              <tbody>
                {ultimas.map(c => (
                  <tr key={c.id}>
                    <td>{new Date(c.fecha_solicitud).toLocaleDateString()}</td>
                    <td>{c.nombre_estudiante}</td>
                    <td>{c.area_destino}</td>
                    <td>{c.estatus}</td>
                    <td>{c.prioridad}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </div>
  );
};

export default ChannelStatus;