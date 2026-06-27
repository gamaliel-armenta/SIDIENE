// src/features/expedientes/components/RecordViewer.tsx
import type { Expediente } from '../types';
import styles from '../styles/Expedientes.module.css';

interface RecordViewerProps {
  expediente: Expediente | null;
  loading: boolean;
}

export const RecordViewer = ({ expediente, loading }: RecordViewerProps) => {
  if (loading) return <div className={styles.loading}>Cargando expediente...</div>;
  if (!expediente) return <div className={styles.emptyState}>No se encontró expediente</div>;

  return (
    <div className={styles.expedienteSection}>
      <h2 className={styles.expedienteTitle}>
        Expediente de {expediente.estudiante?.nombres} {expediente.estudiante?.apellidoPaterno}
      </h2>
      <div className={styles.incidentList}>
        {expediente.incidencias.map((inc) => (
          <div key={inc.id_incidencia} className={styles.incidentItem}>
            <div className={styles.incidentHeader}>
              <span className={`${styles.severityBadge} ${styles[inc.nivelSeveridad?.toLowerCase() || '']}`}>
                {inc.nivelSeveridad}
              </span>
              <span>{new Date(inc.fecha).toLocaleDateString()}</span>
            </div>
            <div className={styles.incidentContent}>
              <h3>{inc.motivo}</h3>
              <p>{inc.descripcion}</p>
              {inc.acuerdos.length > 0 && (
                <div className={styles.acuerdoSection}>
                  <h4>Acuerdos:</h4>
                  {inc.acuerdos.map((ac) => (
                    <div key={ac.id} className={styles.acuerdoItem}>
                      <div className={styles.acuerdoStatus} data-status={ac.estatus}>{ac.estatus}</div>
                      <p>{ac.descripcion}</p>
                      <small>Creado: {new Date(ac.fechaCreacion).toLocaleDateString()}</small>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};