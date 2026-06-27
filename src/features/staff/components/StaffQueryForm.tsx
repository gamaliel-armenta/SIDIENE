// src/features/staff/components/StaffQueryForm.tsx
import { useForm, Controller } from 'react-hook-form';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import styles from '../styles/Staff.module.css';

interface QueryFilters {
  searchQuery: string;
  rol: string[];
}

interface StaffQueryFormProps {
  onSubmit: (filters: QueryFilters) => void;
  isLoading?: boolean;
}

const rolOptions = [
  { value: 'DIRECTIVO', label: 'Directivo' },
  { value: 'PREFECTO', label: 'Prefecto' },
  { value: 'DOCENTE', label: 'Docente' },
  { value: 'TRABAJADOR SOCIAL', label: 'Trabajador Social' },
];

// Convierte un array de strings a array de objetos {value, label}
const stringArrayToOptions = (values: string[]) => {
  return values.map(v => ({ value: v, label: v }));
};

// Convierte array de opciones a array de strings
const optionsToStringArray = (options: any[]) => {
  return options.map(opt => opt.value);
};

export const StaffQueryForm = ({ onSubmit, isLoading }: StaffQueryFormProps) => {
  const { register, control, handleSubmit } = useForm<QueryFilters>({
    defaultValues: { searchQuery: '', rol: [] },
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.queryForm}>
      <h2 className={styles.formTitle}>Consultar Personal</h2>
      <InputField label="Buscar por Nombre o CURP" placeholder="Nombre, CURP, etc." {...register('searchQuery')} />
      <div className={styles.filterGrid}>
        <Controller
          name="rol"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Rol"
              options={rolOptions}
              isMulti={true}
              value={stringArrayToOptions(field.value)}
              onChange={(newValue) => field.onChange(optionsToStringArray(newValue as any[]))}
            />
          )}
        />
      </div>
      <div className={styles.formActions}>
        <Button type="button" variant="secondary" onClick={() => window.history.back()}>Volver</Button>
        <Button type="submit" loading={isLoading}>Buscar</Button>
      </div>
    </form>
  );
};