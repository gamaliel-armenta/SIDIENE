// src/features/expedientes/pages/CreateRecord.tsx
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { RecordForm } from '../components/RecordForm';
import { useExpedientes } from '../hooks/useExpedientes';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Expedientes.module.css';

const CreateRecord = () => {
  const navigate = useNavigate();
  const { createExpediente, loading } = useExpedientes();
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const handleSubmit = async (curp: string) => {
    try {
      await createExpediente(curp);
      setAlert({ message: 'Expediente creado exitosamente', type: 'success' });
      setTimeout(() => navigate('/ViewRecord'), 2000);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Crear Expediente</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <RecordForm onSubmit={handleSubmit} isSubmitting={loading} />
    </div>
  );
};

export default CreateRecord;