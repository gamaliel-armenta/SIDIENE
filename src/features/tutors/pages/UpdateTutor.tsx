// src/features/tutors/pages/UpdateTutor.tsx
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import InputField from '../../../features/shared/components/InputField/InputField';
import Button from '../../../features/shared/components/Button/Button';
import { TutorForm } from '../components/TutorForm';
import { useTutors } from '../hooks/useTutors';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Tutors.module.css';

const UpdateTutor = () => {
  const navigate = useNavigate();
  const { getByCurp, update, loading } = useTutors();
  const [searchCurp, setSearchCurp] = useState('');
  const [tutor, setTutor] = useState<any>(null);
  const [alert, setAlert] = useState<any>(null);
  const [isSearching, setIsSearching] = useState(false);

  const handleSearch = async () => {
    if (!searchCurp.trim()) {
      setAlert({ message: 'Ingrese un CURP válido', type: 'error' });
      return;
    }
    setIsSearching(true);
    const found = await getByCurp(searchCurp);
    if (found) {
      setTutor(found);
      setAlert(null);
    } else {
      setTutor(null);
      setAlert({ message: 'Tutor no encontrado', type: 'warning' });
    }
    setIsSearching(false);
  };

  const handleUpdate = async (data: any) => {
    try {
      await update(searchCurp, data);
      setAlert({ message: 'Tutor actualizado', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 1500);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Actualizar Tutor</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      {!tutor ? (
        <div className={styles.searchSection}>
          <InputField label="CURP" value={searchCurp} onChange={(e) => setSearchCurp(e.target.value)} />
          <Button onClick={handleSearch} loading={isSearching}>Buscar</Button>
        </div>
      ) : (
        <TutorForm
          defaultValues={{
            curp: tutor.curp,
            nombres: tutor.nombres,
            apellidoPaterno: tutor.apellidoPaterno,
            apellidoMaterno: tutor.apellidoMaterno,
            telefono: tutor.telefono,
            email: tutor.email,
            parentescoId: tutor.parentescoId?.toString(),
          }}
          onSubmit={handleUpdate}
          isSubmitting={loading}
          submitLabel="Guardar Cambios"
        />
      )}
    </div>
  );
};

export default UpdateTutor;