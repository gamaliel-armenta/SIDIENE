// src/features/incidents/components/IncidentForm.tsx
import { useForm, Controller } from 'react-hook-form';
import { z } from 'zod';
import { useEffect, useState } from 'react';
import InputField from '../../../features/shared/components/InputField/InputField';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import Modal from '../../../features/shared/components/Modal/Modal';
import styles from '../styles/Incidents.module.css';
import DateField from '../../shared/components/DateField/DateField';
import { studentsApi } from '../../students/services/studentsApi';

// Mapeo de severidades a sus motivos posibles
const motivosPorSeveridad: Record<string, string[]> = {
  LEVE: ['Falta de respeto', 'Llegada tarde', 'No llevar material', 'Interrupción en clase'],
  SEVERO: ['Uso de celular', 'Agresión verbal', 'Daño a propiedad', 'Reincidencia de faltas leves'],
  GRAVE: ['Agresión física', 'Acoso escolar', 'Amenazas', 'Vandalismo grave'],
};

const incidentSchema = z.object({
  id_estudiante: z.string().min(1, 'Seleccione un estudiante'),
  fecha: z.string().min(1, 'Fecha requerida'),
  nivel_severidad: z.string().min(1, 'Severidad requerida'),
  motivo: z.string().min(1, 'Motivo requerido'),
  descripcion: z.string().min(1, 'Descripción requerida'),
});

type IncidentFormData = z.infer<typeof incidentSchema>;

interface IncidentFormProps {
  defaultValues?: Partial<IncidentFormData>;
  onSubmit: (data: IncidentFormData) => void;
  isSubmitting?: boolean;
  submitLabel?: string;
}

const severityOptions = [
  { value: 'LEVE', label: 'Leve' },
  { value: 'SEVERO', label: 'Severo' },
  { value: 'GRAVE', label: 'Grave' },
];

// Opciones para grado y grupo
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

// Función auxiliar para obtener opción desde valor
const getOption = (value: string, options: { value: string; label: string }[]) => {
  return options.find(opt => opt.value === value) || null;
};

// Funciones auxiliares para react-select
const stringToOption = (value: string) => {
  if (!value) return null;
  return { value, label: value };
};
const optionToString = (option: { value: string; label: string } | null) => {
  return option?.value || '';
};

export const IncidentForm = ({ defaultValues, onSubmit, isSubmitting, submitLabel = 'Guardar' }: IncidentFormProps) => {
  const { register, control, handleSubmit, watch, setValue, formState: { errors } } = useForm<IncidentFormData>({
    defaultValues,
  });

  // Estados para el modal y filtros
  const [grado, setGrado] = useState('');
  const [grupo, setGrupo] = useState('');
  const [students, setStudents] = useState<any[]>([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [loadingStudents, setLoadingStudents] = useState(false);

  const selectedSeverity = watch('nivel_severidad');
  const motivoOptions = selectedSeverity ? motivosPorSeveridad[selectedSeverity] || [] : [];

  // Limpiar el motivo cuando cambie la severidad
  useEffect(() => {
    if (selectedSeverity) {
      setValue('motivo', '');
    }
  }, [selectedSeverity, setValue]);

  // Cargar estudiantes cuando grado y grupo estén seleccionados
  const fetchStudents = async () => {
    if (!grado || !grupo) return;
    setLoadingStudents(true);
    try {
      const res = await studentsApi.getAll({
        grado: [grado],
        grupo: [grupo],
      });
      setStudents(res.data.data);
    } catch (error) {
      console.error('Error cargando estudiantes:', error);
      setStudents([]);
    } finally {
      setLoadingStudents(false);
    }
  };

  useEffect(() => {
    if (grado && grupo) {
      fetchStudents();
    } else {
      setStudents([]);
    }
  }, [grado, grupo]);

  const filteredStudents = students.filter(s =>
    `${s.nombres} ${s.apellidoPaterno} ${s.apellidoMaterno || ''} ${s.curp}`
      .toLowerCase()
      .includes(searchTerm.toLowerCase())
  );

  const handleSelectStudent = (curp: string) => {
    setValue('id_estudiante', curp);
    setIsModalOpen(false);
  };

  return (
    <>
      <form onSubmit={handleSubmit(onSubmit)} className={styles.form}>
        <div className={styles.formGrid}>
          {/* Filtros de grado y grupo */}
          <div className={styles.filterGroup}>
         <SelectField
            label="Grado"
            options={gradoOptions}
            value={getOption(grado, gradoOptions)}
            onChange={(opt) => setGrado(opt?.value || '')}
          />
          <SelectField
            label="Grupo"
            options={grupoOptions}
            value={getOption(grupo, grupoOptions)}
            onChange={(opt) => setGrupo(opt?.value || '')}
            isDisabled={!grado}
          />
            <Button
              type="button"
              variant="secondary"
              onClick={() => setIsModalOpen(true)}
              disabled={!grado || !grupo || loadingStudents}
            >
              Seleccionar Estudiante
            </Button>
          </div>

          {/* Estudiante seleccionado (solo lectura) */}
          <InputField
            label="Estudiante Seleccionado"
            value={students.find(s => s.curp === watch('id_estudiante'))?.nombres + ' ' +students.find(s => s.curp === watch('id_estudiante'))?.apellidoPaterno + ' ' + students.find(s => s.curp === watch('id_estudiante'))?.apellidoMaterno|| ''}
            disabled
          />

          {/* Fecha */}
          <Controller
            name="fecha"
            control={control}
            render={({ field }) => (
              <DateField
                label="Fecha"
                selected={field.value ? new Date(field.value) : null}
                onChange={(date) => field.onChange(date ? date.toISOString().split('T')[0] : '')}
              />
            )}
          />
          {errors.fecha && <span className={styles.errorMessage}>{errors.fecha.message}</span>}

          {/* Severidad */}
        <Controller
          name="nivel_severidad"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Severidad"
              options={severityOptions}
              value={getOption(field.value, severityOptions)}
              onChange={(opt) => field.onChange(opt?.value || '')}
              error={errors.nivel_severidad?.message}
            />
          )}
        />

          {/* Motivo */}
        <Controller
          name="motivo"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Motivo"
              options={
                motivoOptions.length > 0
                  ? motivoOptions.map(m => ({ value: m, label: m }))
                  : [{ value: '', label: 'Primero selecciona una severidad' }]
              }
              value={getOption(field.value, motivoOptions.map(m => ({ value: m, label: m })))}
              onChange={(opt) => field.onChange(opt?.value || '')}
              error={errors.motivo?.message}
              isDisabled={!selectedSeverity}
            />
          )}
        />

          {/* Descripción */}
          <div className={styles.fullWidth}>
            <InputField
              label="Descripción"
              as="textarea"
              rows={4}
              {...register('descripcion')}
              error={errors.descripcion?.message}
            />
          </div>
        </div>

        <div className={styles.formActions}>
          <Button type="button" variant="secondary" onClick={() => window.history.back()}>Volver</Button>
          <Button type="submit" loading={isSubmitting}>{submitLabel}</Button>
        </div>
      </form>

      {/* Modal para seleccionar estudiante */}
      <Modal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        title="Seleccionar Estudiante"
        size="lg"
      >
        <div className={styles.modalContent}>
          <InputField
            label="Buscar"
            placeholder="Nombre, CURP..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
          {loadingStudents ? (
            <p>Cargando estudiantes...</p>
          ) : filteredStudents.length === 0 ? (
            <p>No hay estudiantes en este grado y grupo</p>
          ) : (
            <div className={styles.studentList}>
              {filteredStudents.map((student) => (
                <div
                  key={student.curp}
                  className={styles.studentItem}
                  onClick={() => handleSelectStudent(student.curp)}
                >
                  <span>{`${student.nombres} ${student.apellidoPaterno} ${student.apellidoMaterno || ''}`}</span>
                  <small>{student.curp}</small>
                </div>
              ))}
            </div>
          )}
        </div>
      </Modal>
    </>
  );
};