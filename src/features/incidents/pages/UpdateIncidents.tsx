import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { IncidentForm } from '../components/IncidentForm';
import { useIncidents } from '../hooks/useIncidents';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Incidents.module.css';
import InputField from '../../shared/components/InputField/InputField';
import Button from '../../shared/components/Button/Button';

const UpdateIncidents = () => {
  const navigate = useNavigate();
  const { fetchById, update, loading } = useIncidents();
  const [searchId, setSearchId] = useState('');
  const [incident, setIncident] = useState<any>(null);
  const [alert, setAlert] = useState<any>(null);
  const [isSearching, setIsSearching] = useState(false);

  const handleSearch = async () => {
    if (!searchId) {
      setAlert({ message: 'Ingrese un ID de incidencia', type: 'error' });
      return;
    }
    setIsSearching(true);
    const found = await fetchById(Number(searchId));
    if (found) {
      setIncident(found);
      setAlert(null);
    } else {
      setIncident(null);
      setAlert({ message: 'Incidencia no encontrada', type: 'warning' });
    }
    setIsSearching(false);
  };

  const handleUpdate = async (data: any) => {
    try {
      await update(Number(searchId), data);
      setAlert({ message: 'Incidencia actualizada', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 2000);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Actualizar Incidencia</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      {!incident ? (
        <div className={styles.searchSection}>
          <InputField label="ID de Incidencia" value={searchId} onChange={(e) => setSearchId(e.target.value)} />
          <Button onClick={handleSearch} loading={isSearching}>Buscar</Button>
        </div>
      ) : (
        <IncidentForm
          defaultValues={{
            id_estudiante: incident.id_estudiante,
            fecha: incident.fecha,
            nivel_severidad: incident.nivel_severidad,
            motivo: incident.motivo,
            descripcion: incident.descripcion,
          }}
          onSubmit={handleUpdate}
          isSubmitting={loading}
          submitLabel="Guardar Cambios"
          estudiantes={[{ curp: incident.id_estudiante, nombre_completo: incident.nombre_estudiante }]}
        />
      )}
    </div>
  );
};

export default UpdateIncidents;