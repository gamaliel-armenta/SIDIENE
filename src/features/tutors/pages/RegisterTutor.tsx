// src/features/tutors/pages/RegisterTutor.tsx
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { TutorForm } from '../components/TutorForm';
import { useTutors } from '../hooks/useTutors';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Tutors.module.css';

const RegisterTutor = () => {
  const navigate = useNavigate();
  const { create, loading } = useTutors();
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const handleSubmit = async (data: any) => {
    try {
      await create(data);
      setAlert({ message: 'Tutor registrado exitosamente', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 2000);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Registrar Tutor</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <TutorForm onSubmit={handleSubmit} isSubmitting={loading} submitLabel="Registrar" />
    </div>
  );
};

export default RegisterTutor;