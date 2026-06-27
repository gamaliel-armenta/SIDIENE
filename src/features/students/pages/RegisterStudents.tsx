// src/features/students/pages/RegisterStudents.tsx
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { StudentForm } from '../components/StudentForm';
import { useStudents } from '../hooks/useStudents'; // ← descomentado y usado
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from './Students.module.css';

const RegisterStudents = () => {
  const navigate = useNavigate();
  const { create, loading } = useStudents(); // ← ahora se usa
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const handleSubmit = async (data: any) => {
      console.log('Datos enviados al backend:', data); // 👈 Agrega esto

    setAlert(null);
    try {
      await create(data);
      setAlert({ message: 'Estudiante registrado exitosamente', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 2000);
    }catch (err: any) {
        const errorMessage = err.response?.data?.message || err.response?.data?.title || err.message;
        console.error('Error backend:', err.response?.data);
      setAlert({ message: errorMessage || 'Error al registrar estudiante', type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Registrar Estudiante</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <StudentForm onSubmit={handleSubmit} isSubmitting={loading} submitLabel="Registrar" />
    </div>
  );
};

export default RegisterStudents;