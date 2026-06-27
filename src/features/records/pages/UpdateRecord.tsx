// src/features/expedientes/pages/UpdateRecord.tsx
import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useForm, Controller } from 'react-hook-form';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import { AgreementForm } from '../components/AgreementForm';
import { useExpedientes } from '../hooks/useExpedientes';
import { getStudentsByGradeGroup } from '../../../features/students/services/studentsApi';
import Alert from '../../../features/shared/components/Alert/Alert';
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

const UpdateRecord = () => {
  const navigate = useNavigate();
  const { fetchByStudent, expediente, addAcuerdo, loading } = useExpedientes();
  const { control, watch, setValue } = useForm({
    defaultValues: { grado: '', grupo: '', estudiante: '', incidencia: '' },
  });

  const [students, setStudents] = useState<any[]>([]);
  const [loadingStudents, setLoadingStudents] = useState(false);
  const [alert, setAlert] = useState<any>(null);

  const grado = watch('grado');
  const grupo = watch('grupo');
  const selectedStudent = watch('estudiante');
  const selectedIncidencia = watch('incidencia');

  // Cargar estudiantes cuando cambia grado/grupo
  useEffect(() => {
    if (grado && grupo) {
      setLoadingStudents(true);
      getStudentsByGradeGroup(grado, grupo)
        .then(res => {
          setStudents(res.data.data);
          setValue('estudiante', '');
          setValue('incidencia', '');
        })
        .catch(err => console.error(err))
        .finally(() => setLoadingStudents(false));
    } else {
      setStudents([]);
      setValue('estudiante', '');
      setValue('incidencia', '');
    }
  }, [grado, grupo, setValue]);

  // Cargar expediente cuando se selecciona estudiante
  useEffect(() => {
    if (selectedStudent) {
      fetchByStudent(selectedStudent);
    }
  }, [selectedStudent, fetchByStudent]);

  // Opciones de estudiantes
  const estudianteOptions = [
    { value: '', label: loadingStudents ? 'Cargando...' : 'Seleccione estudiante' },
    ...students.map(s => ({ value: s.curp, label: `${s.nombres} ${s.apellidoPaterno || s.apellido_paterno || ''}`.trim() })),
  ];

  // Opciones de incidencias
  const incidenciaOptions = (expediente?.incidencias || []).map(i => ({
    value: i.id_incidencia?.toString() || i.id?.toString(),
    label: `${i.motivo} (${new Date(i.fecha).toLocaleDateString()})`,
  }));

  const handleAddAcuerdo = async (data: any) => {
    if (!selectedIncidencia) return;
    try {
      await addAcuerdo(Number(selectedIncidencia), data);
      setAlert({ message: 'Acuerdo agregado correctamente', type: 'success' });
      // Recargar expediente para actualizar la lista de acuerdos
      await fetchByStudent(selectedStudent);
      setValue('incidencia', '');
    } catch (err: any) {
      setAlert({ message: err.message, type: 'error' });
    }
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Agregar Acuerdo a Incidencia</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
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
              isDisabled={!grado}
            />
          )}
        />
        <Controller
          name="estudiante"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Estudiante"
              options={estudianteOptions}
              value={getOption(field.value, estudianteOptions)}
              onChange={(opt) => field.onChange(opt?.value || '')}
              isDisabled={!grado || !grupo || loadingStudents}
            />
          )}
        />
        <Controller
          name="incidencia"
          control={control}
          render={({ field }) => (
            <SelectField
              label="Incidencia"
              options={incidenciaOptions}
              value={getOption(field.value, incidenciaOptions)}
              onChange={(opt) => field.onChange(opt?.value || '')}
              isDisabled={!expediente || expediente.incidencias.length === 0}
            />
          )}
        />
      </div>
      {selectedIncidencia && (
        <AgreementForm onSubmit={handleAddAcuerdo} isSubmitting={loading} />
      )}
    </div>
  );
};

export default UpdateRecord;