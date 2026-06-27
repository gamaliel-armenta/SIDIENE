// src/features/staff/components/StaffForm.tsx
import { useForm, Controller } from 'react-hook-form';
import { z } from 'zod';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import styles from '../styles/Staff.module.css';

const staffSchema = z.object({
  curp: z.string().length(18, 'CURP debe tener 18 caracteres'),
  nombres: z.string().min(1, 'Nombres requeridos'),
  apellidoPaterno: z.string().min(1, 'Apellido paterno requerido'),
  apellidoMaterno: z.string().optional(),
  telefono: z.string().min(10, 'Teléfono debe tener 10 dígitos').regex(/^\d+$/, 'Solo números'),
  rol: z.string().min(1, 'Rol requerido'),
  estatus: z.string().optional(),
});

type StaffFormData = z.infer<typeof staffSchema>;

interface StaffFormProps {
  defaultValues?: Partial<StaffFormData>;
  onSubmit: (data: StaffFormData) => void;
  isSubmitting?: boolean;
  submitLabel?: string;
}

const rolOptions = [
  { value: 'DIRECTIVO', label: 'Directivo' },
  { value: 'PREFECTO', label: 'Prefecto' },
  { value: 'DOCENTE', label: 'Docente' },
  { value: 'TRABAJADOR SOCIAL', label: 'Trabajador Social' },
];

const estatusOptions = [
  { value: 'ACTIVO', label: 'ACTIVO' },
  { value: 'INACTIVO', label: 'INACTIVO' },
  { value: 'JUBILADO', label: 'JUBILADO' },
];

const stringToOption = (value: string) => {
  if (!value) return null;
  return { value, label: value };
};

const optionToString = (option: { value: string; label: string } | null) => {
  return option?.value || '';
};

export const StaffForm = ({ defaultValues, onSubmit, isSubmitting, submitLabel = 'Guardar' }: StaffFormProps) => {
  const { register, control, handleSubmit, formState: { errors } } = useForm<StaffFormData>({
    //resolver: zodResolver(staffSchema),
    defaultValues,
  });

  const isEditMode = !!defaultValues?.curp;

  return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.form}>
      <div className={styles.formGrid}>
        <div className={styles.column}>
          <h3 className={styles.columnTitle}>Información Personal</h3>
          <InputField label="CURP" {...register('curp')} error={errors.curp?.message} disabled={isEditMode} />
          <InputField label="Nombres" {...register('nombres')} error={errors.nombres?.message} />
          <InputField label="Apellido Paterno" {...register('apellidoPaterno')} error={errors.apellidoPaterno?.message} />
          <InputField label="Apellido Materno" {...register('apellidoMaterno')} error={errors.apellidoMaterno?.message} />
          <InputField label="Teléfono" {...register('telefono')} error={errors.telefono?.message} />
        </div>
        <div className={styles.column}>
          <h3 className={styles.columnTitle}>Información Laboral</h3>
          
          <Controller
            name="rol"
            control={control}
            render={({ field }) => (
              <SelectField
                label="Rol"
                options={rolOptions}
                value={stringToOption(field.value)}
                onChange={(option) => field.onChange(optionToString(option))}
                error={errors.rol?.message}
              />
            )}
          />

          {isEditMode && (
            <Controller
              name="estatus"
              control={control}
              render={({ field }) => (
                <SelectField
                  label="Estatus"
                  options={estatusOptions}
                  value={stringToOption(field.value)}
                  onChange={(option) => field.onChange(optionToString(option))}
                  error={errors.estatus?.message}
                />
              )}
            />
          )}
        </div>
      </div>
      <div className={styles.formActions}>
        <Button type="button" variant="secondary" onClick={() => window.history.back()}>Volver</Button>
        <Button type="submit" loading={isSubmitting}>{submitLabel}</Button>
      </div>
    </form>
  );
};