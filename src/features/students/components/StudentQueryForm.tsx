// src/features/students/components/StudentQueryForm.tsx
import { useForm } from 'react-hook-form';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import styles from '../pages/Students.module.css';

interface QueryFilters {
  searchQuery: string;
  grado: string[];
  grupo: string[];
}

interface StudentQueryFormProps {
  onSubmit: (filters: QueryFilters) => void;
  isLoading?: boolean;
}

const gradoOptions = [
  { value: '', label: 'Todos' },
  { value: '1', label: '1°' },
  { value: '2', label: '2°' },
  { value: '3', label: '3°' },
];

const grupoOptions = [
  { value: '', label: 'Todos' },
  { value: 'A', label: 'A' },
  { value: 'B', label: 'B' },
  { value: 'C', label: 'C' },
  { value: 'D', label: 'D' },
  { value: 'E', label: 'E' },
  { value: 'F', label: 'F' },
];

export const StudentQueryForm = ({ onSubmit, isLoading }: StudentQueryFormProps) => {
  const { register, handleSubmit } = useForm<QueryFilters>({
    defaultValues: { searchQuery: '', grado: [], grupo: [] },
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.queryForm}>
      <h2 className={styles.formTitle}>Consultar Alumnado</h2>
      <InputField label="Buscar por Nombre o CURP" placeholder="Nombre, CURP, etc." {...register('searchQuery')} />
      <div className={styles.filterGrid}>
        <SelectField label="Grado" options={gradoOptions} {...register('grado')} />
        <SelectField label="Grupo" options={grupoOptions} {...register('grupo')} />
      </div>
      <div className={styles.formActions}>
        <Button type="button" variant="secondary" >Volver</Button>
        <Button type="submit" loading={isLoading}>Buscar</Button>
      </div>
    </form>
  );
};