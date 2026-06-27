// src/features/canalizaciones/pages/ReadCanalizaciones.tsx

import { useState, useEffect } from 'react';
import { CanalizacionQueryForm } from '../components/CanalizacionQueryForm';
import { Table } from '../../shared/components/Table/Table';
import { useCanalizaciones } from '../hooks/useCanalizaciones';
import Alert from '../../shared/components/Alert/Alert';
import styles from '../styles/Canalizaciones.module.css';

// Define las columnas para la tabla genérica
const canalizacionColumns = [
  { key: 'id', header: 'ID' },
  { key: 'nombre_estudiante', header: 'Estudiante' },
  { key: 'fecha_solicitud', header: 'Fecha', render: (c: any) => new Date(c.fecha_solicitud).toLocaleDateString() },
  { key: 'area_destino', header: 'Área Destino' },
  { key: 'motivo', header: 'Motivo' },
  { key: 'estatus', header: 'Estatus' },
  { key: 'prioridad', header: 'Prioridad' },
];

const ReadCanalizaciones = () => {
  const { canalizaciones, loading, error, fetchAll } = useCanalizaciones();
  const [alert, setAlert] = useState<any>(null);

  const handleSearch = async (filters: any) => {
    await fetchAll(filters);
    if (canalizaciones.length === 0) setAlert({ message: 'No se encontraron canalizaciones', type: 'warning' });
  };

  useEffect(() => {
    if (error) setAlert({ message: error, type: 'error' });
  }, [error]);

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Consultar Canalizaciones</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <CanalizacionQueryForm onSubmit={handleSearch} isLoading={loading} />
      <Table
        data={canalizaciones}
        columns={canalizacionColumns}
        keyExtractor={(c) => c.id}
        isLoading={loading}
        emptyMessage="No hay canalizaciones registradas"
      />
    </div>
  );
};

export default ReadCanalizaciones;