// src/features/expedientes/components/RecordQueryForm.tsx
import { useForm, Controller } from 'react-hook-form';
import SelectField from '../../shared/components/SelectField/SelectField';
import Button from '../../shared/components/Button/Button';
import styles from '../styles/Expedientes.module.css';

const gradoOptions = [
  { value: '', label: 'Seleccione grado' },
  { value: '1', label: '1°' },
  { value: '2', label: '2°' },
  { value: '3', label: '3°' },
];
const grupoOptions = [
  { value: '', label: 'Seleccione grupo' },
  { value: 'A', label: 'A' },
  { value: 'B', label: 'B' },
  { value: 'C', label: 'C' },
  { value: 'D', label: 'D' },
  { value: 'E', label: 'E' },
  { value: 'F', label: 'F' },
];

const getOption = (value: string, options: { value: string; label: string }[]) => {
  return options.find(opt => opt.value === value) || null;
};

interface QueryFilters {
  grado: string;
  grupo: string;
}

interface RecordQueryFormProps {
  onSubmit: (filters: QueryFilters) => void;
  isLoading?: boolean;
}

export const RecordQueryForm = ({ onSubmit, isLoading }: RecordQueryFormProps) => {
  const { control, handleSubmit } = useForm<QueryFilters>({
    defaultValues: { grado: '', grupo: '' },
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.queryForm}>
      <h2 className={styles.formTitle}>Consultar Expedientes</h2>
      <div className={styles.filterGrid}>
        <Controller
          name="grado"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Grado"
              options={gradoOptions}
              value={getOption(field.value, gradoOptions)}
              onChange={(opt) => field.onChange(opt?.value || '')}
            />
          )}
        />
        <Controller
          name="grupo"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Grupo"
              options={grupoOptions}
              value={getOption(field.value, grupoOptions)}
              onChange={(opt) => field.onChange(opt?.value || '')}
            />
          )}
        />
      </div>
      <div className={styles.formActions}>
        <Button type="submit" loading={isLoading}>Buscar</Button>
      </div>
    </form>
  );
};