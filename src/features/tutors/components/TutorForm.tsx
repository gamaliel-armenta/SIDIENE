// src/features/tutors/components/TutorForm.tsx
import { useForm, Controller } from 'react-hook-form';
import { z } from 'zod';
import { useState } from 'react';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import { StudentSelector } from './StudentSelector';
import styles from '../styles/Tutors.module.css';

const tutorSchema = z.object({
  curp: z.string().length(18, 'CURP debe tener 18 caracteres'),
  nombres: z.string().min(1, 'Nombres requeridos'),
  apellidoPaterno: z.string().min(1, 'Apellido paterno requerido'),
  apellidoMaterno: z.string().optional(),
  telefono: z.string().min(10, 'Teléfono debe tener 10 dígitos').regex(/^\d+$/, 'Solo números'),
  email: z.string().email('Email inválido').optional().or(z.literal('')),
  parentescoId: z.string().min(1, 'Parentesco requerido'),
});

type TutorFormData = z.infer<typeof tutorSchema>;

const parentescoOptions = [
  { value: '1', label: 'Madre' },
  { value: '2', label: 'Padre' },
  { value: '3', label: 'Tutor' },
];

// Función auxiliar para convertir string a objeto { value, label }
const getOption = (value: string, options: { value: string; label: string }[]) => {
  return options.find(opt => opt.value === value) || null;
};

interface TutorFormProps {
  defaultValues?: Partial<TutorFormData>;
  onSubmit: (data: any) => void;
  isSubmitting?: boolean;
  submitLabel?: string;
}

export const TutorForm = ({ defaultValues, onSubmit, isSubmitting, submitLabel = 'Guardar' }: TutorFormProps) => {
  const { register, control, handleSubmit, setValue, watch, formState: { errors } } = useForm<TutorFormData>({
    defaultValues,
  });
  const [selectedStudents, setSelectedStudents] = useState<string[]>(defaultValues?.estudiantes || []);

  const handleStudentSelect = (curp: string, nombre: string) => {
    if (!selectedStudents.includes(curp)) {
      setSelectedStudents([...selectedStudents, curp]);
    }
  };

  const removeStudent = (curp: string) => {
    setSelectedStudents(selectedStudents.filter(c => c !== curp));
  };

  const handleFormSubmit = (data: TutorFormData) => {
    onSubmit({
      ...data,
      parentescoId: parseInt(data.parentescoId),
      estudiantes: selectedStudents,
    });
  };

  return (
    <form onSubmit={handleSubmit(handleFormSubmit)} className={styles.form}>
      <div className={styles.formGrid}>
        <div className={styles.column}>
          <h3 className={styles.columnTitle}>Datos del Tutor</h3>
          <InputField label="CURP" {...register('curp')} error={errors.curp?.message} disabled={!!defaultValues?.curp} />
          <InputField label="Nombres" {...register('nombres')} error={errors.nombres?.message} />
          <InputField label="Apellido Paterno" {...register('apellidoPaterno')} error={errors.apellidoPaterno?.message} />
          <InputField label="Apellido Materno" {...register('apellidoMaterno')} error={errors.apellidoMaterno?.message} />
          <InputField label="Teléfono" {...register('telefono')} error={errors.telefono?.message} />
          <InputField label="Email" type="email" {...register('email')} error={errors.email?.message} />
          
          {/* Parentesco: usar Controller en lugar de register */}
          <Controller
            name="parentescoId"
            control={control}
            render={({ field }) => (
              <SelectField
                label="Parentesco"
                options={parentescoOptions}
                value={getOption(field.value, parentescoOptions)}
                onChange={(opt) => field.onChange(opt?.value || '')}
                error={errors.parentescoId?.message}
              />
            )}
          />
        </div>
        <div className={styles.column}>
          <h3 className={styles.columnTitle}>Estudiantes a Cargo</h3>
          <StudentSelector onSelectStudent={handleStudentSelect} />
          {selectedStudents.length > 0 && (
            <div className={styles.selectedStudentsList}>
              {selectedStudents.map(curp => (
                <div key={curp} className={styles.selectedStudentBadge}>
                  <span>{curp}</span>
                  <button type="button" onClick={() => removeStudent(curp)}>×</button>
                </div>
              ))}
            </div>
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