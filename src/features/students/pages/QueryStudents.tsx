// src/features/students/pages/QueryStudents.tsx
import { useState, useEffect } from 'react';
import { StudentQueryForm } from '../components/StudentQueryForm';
import { Table } from '../../../features/shared/components/Table/Table';
import { useStudents } from '../hooks/useStudents'; // Mantenido comentado
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../pages/Students.module.css';

// Definir columnas para la tabla de estudiantes
const studentColumns = [
  { key: 'curp', header: 'CURP' },
  { key: 'nombres', header: 'Nombres' },
  { key: 'apellidoPaterno', header: 'Apellido Paterno' },
  { key: 'apellidoMaterno', header: 'Apellido Materno' },
  { key: 'grado', header: 'Grado' },
  { key: 'grupo', header: 'Grupo' },
];

const QueryStudents = () => {
  const { students, loading, error, fetchAll } = useStudents(); // ← usar hook
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' | 'warning' } | null>(null);

  const handleSearch = async (filters: any) => {
    await fetchAll(filters);
  };

  useEffect(() => {
    if (error) setAlert({ message: error, type: 'error' });
  }, [error]);

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Consultar Estudiantes</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <StudentQueryForm onSubmit={handleSearch} isLoading={loading} />
      <Table
        data={students}
        columns={studentColumns}
        keyExtractor={(student) => student.curp}
        isLoading={loading}
        emptyMessage="No se encontraron estudiantes"
      />
    </div>
  );
};

export default QueryStudents;