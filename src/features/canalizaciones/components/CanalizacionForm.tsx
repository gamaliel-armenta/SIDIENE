// src/features/canalizaciones/components/CanalizacionForm.tsx

import { useForm } from 'react-hook-form';
import { z } from 'zod';
import InputField from '../../shared/components/InputField/InputField';
import SelectField from '../../shared/components/SelectField/SelectField';
import Button from '../../shared/components/Button/Button';
import { areasDestinoList } from '../types';
import styles from '../styles/Canalizaciones.module.css';

const canalizacionSchema = z.object({
  id_estudiante: z.string().min(1, 'Seleccione un estudiante'),
  area_destino: z.string().min(1, 'Área destino requerida'),
  motivo: z.string().min(1, 'Motivo requerido'),
  descripcion: z.string().min(1, 'Descripción requerida'),
  prioridad: z.string().min(1, 'Prioridad requerida'),
});

type CanalizacionFormData = z.infer<typeof canalizacionSchema>;

const prioridadOptions = [
  { value: 'BAJA', label: 'Baja' },
  { value: 'MEDIA', label: 'Media' },
  { value: 'ALTA', label: 'Alta' },
];

const areaOptions = [
  { value: '', label: 'Seleccione área' },
  ...areasDestinoList.map(a => ({ value: a, label: a })),
];

interface CanalizacionFormProps {
  defaultValues?: Partial<CanalizacionFormData>;
  onSubmit: (data: CanalizacionFormData) => void;
  isSubmitting?: boolean;
  submitLabel?: string;
  estudiantes?: { curp: string; nombre_completo: string }[];
}

export const CanalizacionForm = ({ defaultValues, onSubmit, isSubmitting, submitLabel = 'Guardar', estudiantes = [] }: CanalizacionFormProps) => {
  const { register, handleSubmit, formState: { errors } } = useForm<CanalizacionFormData>({
    defaultValues,
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.form}>
      <div className={styles.formGrid}>
        <SelectField
          label="Estudiante"
          options={[
            { value: '', label: 'Seleccione estudiante' },
            ...estudiantes.map(e => ({ value: e.curp, label: e.nombre_completo })),
          ]}
          {...register('id_estudiante')}
          error={errors.id_estudiante?.message}
        />
        <SelectField label="Área Destino" options={areaOptions} {...register('area_destino')} error={errors.area_destino?.message} />
        <SelectField label="Prioridad" options={prioridadOptions} {...register('prioridad')} error={errors.prioridad?.message} />
        <InputField label="Motivo" {...register('motivo')} error={errors.motivo?.message} />
        <div className={styles.fullWidth}>
          <InputField label="Descripción" as="textarea" rows={4} {...register('descripcion')} error={errors.descripcion?.message} />
        </div>
      </div>
      <div className={styles.formActions}>
        <Button type="submit" loading={isSubmitting}>{submitLabel}</Button>
      </div>
    </form>
  );
};