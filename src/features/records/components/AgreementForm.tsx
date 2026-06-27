// src/features/expedientes/components/AgreementForm.tsx
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import styles from '../styles/Expedientes.module.css';

const acuerdoSchema = z.object({
  descripcion: z.string().min(1, 'Descripción requerida'),
  estatus: z.string().min(1, 'Estatus requerido'),
});

type AcuerdoFormData = z.infer<typeof acuerdoSchema>;

const estatusOptions = [
  { value: 'ABIERTO', label: 'Abierto' },
  { value: 'EN PROCESO', label: 'En Proceso' },
  { value: 'COMPLETADO', label: 'Completado' },
];

interface AgreementFormProps {
  onSubmit: (data: AcuerdoFormData) => void;
  isSubmitting?: boolean;
}

export const AgreementForm = ({ onSubmit, isSubmitting }: AgreementFormProps) => {
  const { register, handleSubmit, formState: { errors } } = useForm<AcuerdoFormData>({
    defaultValues: { estatus: 'ABIERTO' },
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.agreementForm}>
      <h3 className={styles.sectionTitle}>Agregar Acuerdo</h3>
      <div className={styles.formGrid}>
        <div className={styles.fullWidth}>
          <InputField
            label="Descripción"
            as="textarea"
            rows={3}
            {...register('descripcion')}
            error={errors.descripcion?.message}
          />
        </div>
        <SelectField label="Estatus" options={estatusOptions} {...register('estatus')} error={errors.estatus?.message} />
      </div>
      <div className={styles.formActions}>
        <Button type="submit" loading={isSubmitting}>Guardar Acuerdo</Button>
      </div>
    </form>
  );
};