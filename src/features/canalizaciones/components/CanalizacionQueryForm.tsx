// src/features/canalizaciones/components/CanalizacionQueryForm.tsx

import { useForm } from 'react-hook-form';
import InputField from '../../shared/components/InputField/InputField';
import SelectField from '../../shared/components/SelectField/SelectField';
import Button from '../../shared/components/Button/Button';
import { areasDestinoList } from '../types';
import styles from '../styles/Canalizaciones.module.css';

interface QueryFilters {
  id_estudiante: string;
  area_destino: string;
  estatus: string;
  fecha_inicio: string;
  fecha_fin: string;
}

interface CanalizacionQueryFormProps {
  onSubmit: (filters: QueryFilters) => void;
  isLoading?: boolean;
}

const estatusOptions = [
  { value: '', label: 'Todos' },
  { value: 'PENDIENTE', label: 'Pendiente' },
  { value: 'ATENDIDO', label: 'Atendido' },
  { value: 'CERRADO', label: 'Cerrado' },
];
const areaOptions = [
  { value: '', label: 'Todas' },
  ...areasDestinoList.map(a => ({ value: a, label: a })),
];

export const CanalizacionQueryForm = ({ onSubmit, isLoading }: CanalizacionQueryFormProps) => {
  const { register, handleSubmit } = useForm<QueryFilters>({
    defaultValues: { id_estudiante: '', area_destino: '', estatus: '', fecha_inicio: '', fecha_fin: '' },
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.queryForm}>
      <h2 className={styles.formTitle}>Buscar Canalizaciones</h2>
      <div className={styles.filterGrid}>
        <InputField label="CURP del Estudiante" placeholder="CURP" {...register('id_estudiante')} />
        <SelectField label="Área Destino" options={areaOptions} {...register('area_destino')} />
        <SelectField label="Estatus" options={estatusOptions} {...register('estatus')} />
        <InputField label="Fecha Inicio" type="date" {...register('fecha_inicio')} />
        <InputField label="Fecha Fin" type="date" {...register('fecha_fin')} />
      </div>
      <div className={styles.formActions}>
        <Button type="submit" loading={isLoading}>Buscar</Button>
      </div>
    </form>
  );
};