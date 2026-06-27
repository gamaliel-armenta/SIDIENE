// src/features/canalizaciones/pages/UpdateCanalizacion.tsx

import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import InputField from '../../shared/components/InputField/InputField';
import Button from '../../shared/components/Button/Button';
import { CanalizacionForm } from '../components/CanalizacionForm';
import { useCanalizaciones } from '../hooks/useCanalizaciones';
import Alert from '../../shared/components/Alert/Alert';
import styles from '../styles/Canalizaciones.module.css';

const UpdateCanalizacion = () => {
  const navigate = useNavigate();
  const { fetchById, updateCanalizacion, loading } = useCanalizaciones();
  const [searchId, setSearchId] = useState('');
  const [canalizacion, setCanalizacion] = useState<any>(null);
  const [alert, setAlert] = useState<any>(null);
  const [isSearching, setIsSearching] = useState(false);

  const handleSearch = async () => {
    if (!searchId) {
      setAlert({ message: 'Ingrese un ID válido', type: 'error' });
      return;
    }
    setIsSearching(true);
    const found = await fetchById(Number(searchId));
    if (found) {
      setCanalizacion(found);
      setAlert(null);
    } else {
      setCanalizacion(null);
      setAlert({ message: 'Canalización no encontrada', type: 'warning' });
    }
    setIsSearching(false);
  };

  const handleUpdate = async (data: any) => {
    try {
      await updateCanalizacion(Number(searchId), data);
      setAlert({ message: 'Canalización actualizada', type: 'success' });
      setTimeout(() => navigate('/ReadCanalizaciones'), 1500);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Actualizar Canalización</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      {!canalizacion ? (
        <div className={styles.searchSection}>
          <InputField label="ID de Canalización" value={searchId} onChange={(e) => setSearchId(e.target.value)} />
          <Button onClick={handleSearch} loading={isSearching}>Buscar</Button>
        </div>
      ) : (
        <CanalizacionForm
          defaultValues={{
            id_estudiante: canalizacion.id_estudiante,
            area_destino: canalizacion.area_destino,
            motivo: canalizacion.motivo,
            descripcion: canalizacion.descripcion,
            prioridad: canalizacion.prioridad,
          }}
          onSubmit={handleUpdate}
          isSubmitting={loading}
          submitLabel="Guardar Cambios"
          estudiantes={[{ curp: canalizacion.id_estudiante, nombre_completo: canalizacion.nombre_estudiante }]}
        />
      )}
    </div>
  );
};

export default UpdateCanalizacion;