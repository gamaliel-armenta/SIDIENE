// src/features/students/pages/UpdateStudents.tsx
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import InputField from '../../../features/shared/components/InputField/InputField';
import Button from '../../../features/shared/components/Button/Button';
import { StudentForm } from '../components/StudentForm';
import { useStudents } from '../hooks/useStudents'; // ← descomentado y usado
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from './Students.module.css';

const UpdateStudents = () => {
  const navigate = useNavigate();
  const { getByCurp, update, loading } = useStudents(); // ← ahora sí se usa
  const [searchCurp, setSearchCurp] = useState('');
  const [student, setStudent] = useState<any>(null);
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' | 'warning' } | null>(null);
  const [isSearching, setIsSearching] = useState(false);

  // Búsqueda real por CURP
  const handleSearch = async () => {
    if (!searchCurp.trim()) {
      setAlert({ message: 'Ingrese un CURP válido', type: 'error' });
      return;
    }
    setIsSearching(true);
    setAlert(null);

    try {
      const found = await getByCurp(searchCurp);
      if (found) {
        setStudent(found);
      } else {
        setStudent(null);
        setAlert({ message: 'Estudiante no encontrado', type: 'warning' });
      }
    } catch (err: any) {
      setAlert({ message: err.message || 'Error al buscar estudiante', type: 'error' });
      setStudent(null);
    } finally {
      setIsSearching(false);
    }
  };

  // Actualización real
  const handleUpdate = async (data: any) => {
    setAlert(null);
    try {
      await update(searchCurp, data);
      setAlert({ message: 'Estudiante actualizado exitosamente', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 2000);
    } catch (err: any) {
      setAlert({ message: err.message || 'Error al actualizar estudiante', type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Actualizar Estudiante</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      {!student ? (
        <div className={styles.searchSection}>
          <InputField label="CURP" value={searchCurp} onChange={(e) => setSearchCurp(e.target.value)} />
          <Button onClick={handleSearch} loading={isSearching}>Buscar</Button>
        </div>
      ) : (
        <StudentForm
          defaultValues={{
            curp: student.curp,
            nombres: student.nombres,
            apellidoPaterno: student.apellidoPaterno,
            apellidoMaterno: student.apellidoMaterno,
            grado: student.grado,
            grupo: student.grupo,
            anioIngreso: student.anioIngreso,
            estatus: student.estatus,
          }}
          onSubmit={handleUpdate}
          isSubmitting={loading}
          submitLabel="Guardar Cambios"
        />
      )}
    </div>
  );
};

export default UpdateStudents;