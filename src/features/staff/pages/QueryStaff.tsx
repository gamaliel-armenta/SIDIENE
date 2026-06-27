// src/features/staff/pages/QueryStaff.tsx
import { useState, useEffect } from 'react';
import { StaffQueryForm } from '../components/StaffQueryForm';
import { Table } from '../../../features/shared/components/Table/Table';
import { useStaff } from '../hooks/useStaff';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Staff.module.css';

const staffColumns = [
  { key: 'curp', header: 'CURP' },
  { key: 'nombres', header: 'Nombres' },
  { key: 'apellidoPaterno', header: 'Apellido Paterno' },
  { key: 'apellidoMaterno', header: 'Apellido Materno' },
  { key: 'rol', header: 'Rol' },
  { key: 'telefono', header: 'Teléfono' },
];

const QueryStaff = () => {
  const { staffList, loading, error, fetchAll } = useStaff();
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' | 'warning' } | null>(null);

  const handleSearch = async (filters: any) => {
    await fetchAll(filters);
  };

  useEffect(() => {
    if (error) setAlert({ message: error, type: 'error' });
  }, [error]);

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Consultar Personal</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <StaffQueryForm onSubmit={handleSearch} isLoading={loading} />
      <Table
        data={staffList}
        columns={staffColumns}
        keyExtractor={(staff) => staff.curp}
        isLoading={loading}
        emptyMessage="No se encontró personal"
      />
    </div>
  );
};

export default QueryStaff;