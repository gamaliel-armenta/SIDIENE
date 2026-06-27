// src/features/students/components/StudentForm.tsx
import { useForm, Controller } from 'react-hook-form'; // ← importa Controller
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useState } from 'react';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import styles from '../pages/Students.module.css';

const studentSchema = z.object({
  curp: z.string().length(18, 'CURP debe tener 18 caracteres'),
  nombres: z.string().min(1, 'Nombres requeridos'),
  apellidoPaterno: z.string().min(1, 'Apellido paterno requerido'),
  apellidoMaterno: z.string().optional(),
  grado: z.string().min(1, 'Grado requerido'),
  grupo: z.string().min(1, 'Grupo requerido'),
  anioIngreso: z.string().min(4, 'Año de ingreso requerido'),
  estatus: z.string().optional(),
});

type StudentFormData = z.infer<typeof studentSchema>;

interface StudentFormProps {
  defaultValues?: Partial<StudentFormData>;
  onSubmit: (data: StudentFormData) => void;
  isSubmitting?: boolean;
  submitLabel?: string;
}

const gradoOptions = [
  { value: '1', label: '1°' },
  { value: '2', label: '2°' },
  { value: '3', label: '3°' },
];

const grupoOptions = [
  { value: 'A', label: 'A' },
  { value: 'B', label: 'B' },
  { value: 'C', label: 'C' },
  { value: 'D', label: 'D' },
  { value: 'E', label: 'E' },
  { value: 'F', label: 'F' },
];

const estatusOptions = [
  { value: 'ACTIVO', label: 'ACTIVO' },
  { value: 'BAJA ADMINISTRATIVA', label: 'BAJA ADMINISTRATIVA' },
  { value: 'EGRESADO', label: 'EGRESADO' },
];

interface UploadResult {
  success: boolean;
  message: string;
  details?: {
    total?: number;
    valid?: number;
    errors?: string[];
  };
}

export const StudentForm = ({ defaultValues, onSubmit, isSubmitting, submitLabel = 'Guardar' }: StudentFormProps) => {
const { register, control, handleSubmit, formState: { errors } } = useForm<StudentFormData>({
    resolver: zodResolver(studentSchema),
    defaultValues,
  });

    // Estado para carga masiva
  const [file, setFile] = useState<File | null>(null);
  const [uploading, setUploading] = useState(false);
  const [uploadResult, setUploadResult] = useState<UploadResult | null>(null);

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const selected = e.target.files?.[0] || null;
    setFile(selected);
    setUploadResult(null);
  };

const handleMassiveUpload = async () => {
    if (!file) {
      setUploadResult({ success: false, message: 'Selecciona un archivo PDF o Excel' });
      return;
    }
    setUploading(true);
    setUploadResult(null);

    // Simular procesamiento (delay + resultado mock)
    await new Promise((resolve) => setTimeout(resolve, 2000));

    // Simular resultado según extensión
    const fileName = file.name;
    if (fileName.endsWith('.pdf')) {
      setUploadResult({
        success: true,
        message: 'PDF procesado correctamente',
        details: {
          total: 25,
          valid: 22,
          errors: ['CURP inválida: línea 3', 'Nombre vacío: línea 7', 'Grado incorrecto: línea 12'],
        },
      });
    } else if (fileName.endsWith('.xlsx') || fileName.endsWith('.xls')) {
      setUploadResult({
        success: true,
        message: 'Excel procesado correctamente',
        details: {
          total: 50,
          valid: 48,
          errors: ['Formato de fecha incorrecto: línea 5', 'CURP duplicada: línea 20'],
        },
      });
    } else {
      setUploadResult({
        success: false,
        message: 'Formato no soportado. Usa PDF o Excel (.xlsx, .xls)',
      });
    }
    setUploading(false);
  };

    // Función auxiliar para convertir string a Option de react-select
  const stringToOption = (value: string) => {
    if (!value) return null;
    return { value, label: value };
  };

  // Función auxiliar para convertir Option a string
  const optionToString = (option: { value: string; label: string } | null) => {
    return option?.value || '';
  };

  const isEditMode = !!defaultValues?.curp;


return (
    <form onSubmit={handleSubmit(onSubmit)} className={styles.form}>
      <div className={styles.formGrid}>
        {/* Columna izquierda - mismo código con InputField (usando register) */}
        <div className={styles.column}>
          <h3 className={styles.columnTitle}>Información Personal</h3>
          <InputField label="CURP" {...register('curp')} error={errors.curp?.message} disabled={!!defaultValues?.curp} />
          <InputField label="Nombres" {...register('nombres')} error={errors.nombres?.message} />
          <InputField label="Apellido Paterno" {...register('apellidoPaterno')} error={errors.apellidoPaterno?.message} />
          <InputField label="Apellido Materno" {...register('apellidoMaterno')} error={errors.apellidoMaterno?.message} />
        </div>

        {/* Columna derecha - ahora con Controller para los selects */}
        <div className={styles.column}>
          <h3 className={styles.columnTitle}>Información Escolar</h3>
          
          <Controller
            name="grado"
            control={control}
            render={({ field }) => (
              <SelectField
                label="Grado"
                options={gradoOptions}
                value={stringToOption(field.value)}
                onChange={(option) => field.onChange(optionToString(option))}
                error={errors.grado?.message}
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
                value={stringToOption(field.value)}
                onChange={(option) => field.onChange(optionToString(option))}
                error={errors.grupo?.message}
              />
            )}
          />

          <InputField label="Año de Ingreso" type="text" {...register('anioIngreso')} error={errors.anioIngreso?.message} />

          {defaultValues?.curp && (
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
{/* Sección de carga masiva (solo en modo registro) */}
      {!isEditMode && (
        <div className={styles.massiveUploadSection}>
          <h3 className={styles.columnTitle}>Carga Masiva de Estudiantes</h3>
          <div className={styles.uploadArea}>
            <InputField
              type="file"
              label="Archivo (PDF o Excel)"
              accept=".pdf,.xlsx,.xls"
              onChange={handleFileChange}
            />
            <Button
              type="button"
              variant="secondary"
              onClick={handleMassiveUpload}
              loading={uploading}
              disabled={!file}
            >
              Procesar Archivo
            </Button>
          </div>
          {uploadResult && (
            <div className={`${styles.uploadResult} ${uploadResult.success ? styles.success : styles.error}`}>
              <p><strong>{uploadResult.message}</strong></p>
              {uploadResult.details && (
                <>
                  <p>Total registros: {uploadResult.details.total}</p>
                  <p>Válidos: {uploadResult.details.valid}</p>
                  {uploadResult.details.errors && uploadResult.details.errors.length > 0 && (
                    <details>
                      <summary>Ver errores ({uploadResult.details.errors.length})</summary>
                      <ul>
                        {uploadResult.details.errors.map((err, idx) => (
                          <li key={idx}>{err}</li>
                        ))}
                      </ul>
                    </details>
                  )}
                </>
              )}
            </div>
          )}
        </div>
      )}

<div className={styles.formActions}>
        <Button type="button" variant="secondary" onClick={() => window.history.back()}>Volver</Button>
        <Button type="submit" loading={isSubmitting}>{submitLabel}</Button>
      </div>
    </form>
  );
};