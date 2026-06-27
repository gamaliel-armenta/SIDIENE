// src/features/incidents/components/IncidentQueryForm.tsx
import { useForm, Controller } from 'react-hook-form';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import styles from '../styles/Incidents.module.css';

interface QueryFilters {
  fecha: string;
  nombre: string;
  severidad: string;
}

interface IncidentQueryFormProps {
  onSubmit: (filters: QueryFilters) => void;
  isLoading?: boolean;
}

const severityOptions = [
  { value: '', label: 'Todos' },
  { value: 'LEVE', label: 'Leve' },
  { value: 'SEVERO', label: 'Severo' },
  { value: 'GRAVE', label: 'Grave' },
];

// Función auxiliar para convertir string a objeto { value, label } para react-select
const getOption = (value: string, options: { value: string; label: string }[]) => {
  return options.find(opt => opt.value === value) || null;
};

export const IncidentQueryForm = ({ onSubmit, isLoading }: IncidentQueryFormProps) => {
  const { register, control, handleSubmit } = useForm<QueryFilters>({
    defaultValues: { fecha: '', nombre: '', severidad: '' },
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.queryForm}>
      <h2 className={styles.formTitle}>Buscar Incidencias</h2>
      <div className={styles.filterGrid}>
        <InputField label="Fecha" type="date" {...register('fecha')} />
        <InputField label="Nombre del Estudiante" placeholder="Nombre o CURP" {...register('nombre')} />

        {/* Usamos Controller para el SelectField porque es react-select */}
        <Controller
          name="severidad"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Severidad"
              options={severityOptions}
              value={getOption(field.value, severityOptions)}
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