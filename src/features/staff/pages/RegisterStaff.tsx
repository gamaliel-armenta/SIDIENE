// src/features/staff/pages/RegisterStaff.tsx
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { StaffForm } from '../components/StaffForm';
import { useStaff } from '../hooks/useStaff';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Staff.module.css';

const RegisterStaff = () => {
  const navigate = useNavigate();
  const { create, loading } = useStaff();
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const handleSubmit = async (data: any) => {
    setAlert(null);
    try {
      await create(data);
      setAlert({ message: 'Personal registrado exitosamente', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 2000);
    } catch (err: any) {
      setAlert({ message: err.message || 'Error al registrar personal', type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Registrar Personal</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <StaffForm onSubmit={handleSubmit} isSubmitting={loading} submitLabel="Registrar" />
    </div>
  );
};

export default RegisterStaff;