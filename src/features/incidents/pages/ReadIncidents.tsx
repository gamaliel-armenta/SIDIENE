import { useState, useEffect } from 'react';
import { IncidentQueryForm } from '../components/IncidentQueryForm';
import { Table } from '../../../features/shared/components/Table/Table';
import { useIncidents } from '../hooks/useIncidents';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Incidents.module.css';

const incidentColumns = [
  { key: 'nombre_estudiante', header: 'Estudiante' },
  { key: 'fecha', header: 'Fecha', render: (i: any) => new Date(i.fecha).toLocaleDateString() },
  { key: 'nivel_severidad', header: 'Severidad' },
  { key: 'motivo', header: 'Motivo' },
  { key: 'estado', header: 'Estado' },
  { key: 'acciones', header: 'Acciones', render: (i: any) => <button onClick={() => alert(`Ver PDF incidencia ${i.id}`)}>Ver PDF</button> },
];

const ReadIncidents = () => {
  const { incidents, loading, error, fetchAll } = useIncidents();
  const [alert, setAlert] = useState<any>(null);

  const handleSearch = async (filters: any) => {
    await fetchAll(filters);
  };

  useEffect(() => {
    if (error) setAlert({ message: error, type: 'error' });
  }, [error]);

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Consultar Incidencias</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <IncidentQueryForm onSubmit={handleSearch} isLoading={loading} />
      <Table
        data={incidents}
        columns={incidentColumns}
        keyExtractor={(i) => i.id}
        isLoading={loading}
        emptyMessage="No hay incidencias registradas"
      />
    </div>
  );
};

export default ReadIncidents;