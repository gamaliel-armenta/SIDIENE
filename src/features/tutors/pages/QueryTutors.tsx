// src/features/tutors/pages/QueryTutors.tsx
import { useState } from 'react';
import { StudentSelector } from '../components/StudentSelector';
import { Table } from '../../../features/shared/components/Table/Table';
import { useTutors } from '../hooks/useTutors';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Tutors.module.css';

const tutorColumns = [
  { key: 'curp', header: 'CURP' },
  { key: 'nombres', header: 'Nombres' },
  { key: 'apellidoPaterno', header: 'Apellido Paterno' },
  { key: 'apellidoMaterno', header: 'Apellido Materno' },
  { key: 'telefono', header: 'Teléfono' },
  { key: 'email', header: 'Email' },
  { key: 'parentesco', header: 'Parentesco' },
];

const QueryTutors = () => {
  const { tutors, loading, error, fetchByStudent } = useTutors();
  const [selectedStudentCurp, setSelectedStudentCurp] = useState<string | null>(null);
  const [alert, setAlert] = useState<any>(null);

  const handleSelectStudent = async (curp: string, nombre: string) => {
    setSelectedStudentCurp(curp);
    await fetchByStudent(curp);
  };

  if (error) setAlert({ message: error, type: 'error' });

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Consultar Tutores por Estudiante</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <StudentSelector onSelectStudent={handleSelectStudent} />
      {selectedStudentCurp && (
        <>
          <h2 className={styles.subtitle}>Tutores del estudiante seleccionado</h2>
          <Table
            data={tutors}
            columns={tutorColumns}
            keyExtractor={(t) => t.curp}
            isLoading={loading}
            emptyMessage="No se encontraron tutores para este estudiante"
          />
        </>
      )}
    </div>
  );
};

export default QueryTutors;