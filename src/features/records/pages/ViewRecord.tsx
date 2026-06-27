// src/features/expedientes/pages/ViewRecord.tsx
import { useState } from 'react';
import { RecordQueryForm } from '../components/RecordQueryForm';
import { StudentCardList } from '../components/StudentCardList';
import { RecordViewer } from '../components/RecordViewer';
import { useExpedientes } from '../hooks/useExpedientes';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Expedientes.module.css';

const ViewRecord = () => {
  const { students, loading, fetchStudentsWithExpediente, fetchByStudent, expediente, error } = useExpedientes();
  const [alert, setAlert] = useState<any>(null);
  const [selectedStudentCurp, setSelectedStudentCurp] = useState<string | null>(null);

  const handleSearch = async (filters: any) => {
    await fetchStudentsWithExpediente(filters.grado, filters.grupo);
    setSelectedStudentCurp(null);
  };

  const handleSelectStudent = async (curp: string) => {
    setSelectedStudentCurp(curp);
    await fetchByStudent(curp);
  };

  if (error) setAlert({ message: error, type: 'error' });

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Consultar Expedientes</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <RecordQueryForm onSubmit={handleSearch} isLoading={loading} />
      {students.length > 0 && (
        <StudentCardList
          students={students}
          selectedStudentCurp={selectedStudentCurp}
          onSelectStudent={handleSelectStudent}
        />
      )}
      <RecordViewer expediente={expediente} loading={loading} />
    </div>
  );
};

export default ViewRecord;