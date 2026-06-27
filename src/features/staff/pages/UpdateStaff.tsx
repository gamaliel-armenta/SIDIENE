// src/features/staff/pages/UpdateStaff.tsx
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import InputField from '../../../features/shared/components/InputField/InputField';
import Button from '../../../features/shared/components/Button/Button';
import { StaffForm } from '../components/StaffForm';
import { useStaff } from '../hooks/useStaff';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Staff.module.css';

const UpdateStaff = () => {
  const navigate = useNavigate();
  const { getByCurp, update, loading } = useStaff();
  const [searchCurp, setSearchCurp] = useState('');
  const [staff, setStaff] = useState<any>(null);
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' | 'warning' } | null>(null);
  const [isSearching, setIsSearching] = useState(false);

  const handleSearch = async () => {
    if (!searchCurp.trim()) {
      setAlert({ message: 'Ingrese un CURP válido', type: 'error' });
      return;
    }
    setIsSearching(true);
    const found = await getByCurp(searchCurp);
    if (found) {
      setStaff(found);
      setAlert(null);
    } else {
      setStaff(null);
      setAlert({ message: 'Personal no encontrado', type: 'warning' });
    }
    setIsSearching(false);
  };

  const handleUpdate = async (data: any) => {
    try {
      await update(searchCurp, data);
      setAlert({ message: 'Personal actualizado', type: 'success' });
      setTimeout(() => navigate('/dashboard'), 1500);
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Actualizar Personal</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      {!staff ? (
        <div className={styles.searchSection}>
          <InputField label="CURP" value={searchCurp} onChange={(e) => setSearchCurp(e.target.value)} />
          <Button onClick={handleSearch} loading={isSearching}>Buscar</Button>
        </div>
      ) : (
        <StaffForm
          defaultValues={{
            curp: staff.curp,
            nombres: staff.nombres,
            apellidoPaterno: staff.apellidoPaterno,
            apellidoMaterno: staff.apellidoMaterno,
            telefono: staff.telefono,
            rol: staff.rol,
            estatus: staff.estatus,
          }}
          onSubmit={handleUpdate}
          isSubmitting={loading}
          submitLabel="Guardar Cambios"
        />
      )}
    </div>
  );
};

export default UpdateStaff;