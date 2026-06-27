import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { IncidentForm } from '../components/IncidentForm';
import { useIncidents } from '../hooks/useIncidents';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Incidents.module.css';
import { studentsApi } from '../../students/services/studentsApi';

const CreateIncidents = () => {
  const navigate = useNavigate();
  const { create, loading } = useIncidents();
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' } | null>(null);
  const [estudiantes, setEstudiantes] = useState<any[]>([]);

  useEffect(() => {
    // Cargar estudiantes para el selector (podrías limitar por grado/grupo)
    studentsApi.getAll({}).then(res => {
      setEstudiantes(res.data.data.map((s: any) => ({ curp: s.curp, nombre_completo: `${s.nombres} ${s.apellidoPaterno}` })));
    }).catch(console.error);
  }, []);

  const handleSubmit = async (data: any) => {
    setAlert(null);
    try {
      // Obtener el personal actual (de localStorage)
      const idPersonal = localStorage.getItem('curp') || '';
      const payload = { ...data, id_personal: idPersonal };
      await create(payload);
      setAlert({ message: 'Incidencia registrada exitosamente', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 2000);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Registrar Incidencia</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <IncidentForm
        onSubmit={handleSubmit}
        isSubmitting={loading}
        submitLabel="Registrar"
        estudiantes={estudiantes}
      />
    </div>
  );
};

export default CreateIncidents;