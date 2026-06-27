// src/features/canalizaciones/pages/CreateCanalizacion.tsx

import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { CanalizacionForm } from '../components/CanalizacionForm';
import { useCanalizaciones } from '../hooks/useCanalizaciones';
import Alert from '../../shared/components/Alert/Alert';
import styles from '../styles/Canalizaciones.module.css';

// Datos de prueba para estudiantes (deberían venir del backend)
const mockEstudiantes = [
  { curp: 'MAGS010101HDFXXX01', nombre_completo: 'Ana García Sánchez' },
  { curp: 'PERE020202HDFXXX02', nombre_completo: 'Juan Pérez López' },
];

const CreateCanalizacion = () => {
  const navigate = useNavigate();
  const { createCanalizacion, loading } = useCanalizaciones();
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const handleSubmit = async (data: any) => {
    try {
      await createCanalizacion(data);
      setAlert({ message: 'Canalización registrada exitosamente', type: 'success' });
      setTimeout(() => navigate('/ReadCanalizaciones'), 2000);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Registrar Canalización</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <CanalizacionForm
        onSubmit={handleSubmit}
        isSubmitting={loading}
        submitLabel="Registrar"
        estudiantes={mockEstudiantes}
      />
    </div>
  );
};

export default CreateCanalizacion;