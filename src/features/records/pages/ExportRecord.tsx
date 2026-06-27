// src/features/expedientes/pages/ExportRecord.tsx
import { useState } from 'react';
import { useForm, Controller } from 'react-hook-form';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import Alert from '../../../features/shared/components/Alert/Alert';
import { expedientesApi } from '../services/expedientesApi';
import styles from '../styles/Expedientes.module.css';
import { getStudentsByGradeGroup } from '../../../features/students/services/studentsApi';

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

const ExportRecord = () => {
  const { control, watch } = useForm({ defaultValues: { grado: '', grupo: '', estudiante: '' } });
  const [students, setStudents] = useState<any[]>([]);
  const [loadingStudents, setLoadingStudents] = useState(false);
  const [isExporting, setIsExporting] = useState(false);
  const [alert, setAlert] = useState<any>(null);

  const grado = watch('grado');
  const grupo = watch('grupo');
  const selectedStudent = watch('estudiante');

  const loadStudents = async () => {
    if (!grado || !grupo) return;
    setLoadingStudents(true);
    try {
      const res = await getStudentsByGradeGroup(grado, grupo);
      setStudents(res.data.data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoadingStudents(false);
    }
  };

  const handleSearch = () => {
    loadStudents();
  };

  const handleExport = async () => {
    if (!selectedStudent) {
      setAlert({ message: 'Seleccione un estudiante', type: 'warning' });
      return;
    }
    setIsExporting(true);
    try {
      const blob = await expedientesApi.exportExpediente(selectedStudent);
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `expediente_${selectedStudent}.pdf`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
      setAlert({ message: 'PDF generado exitosamente', type: 'success' });
    } catch (err: any) {
      setAlert({ message: err.message || 'Error al generar PDF', type: 'error' });
    } finally {
      setIsExporting(false);
    }
  };

  const estudianteOptions = [
    { value: '', label: loadingStudents ? 'Cargando...' : 'Seleccione estudiante' },
    ...students.map(s => ({ value: s.curp, label: `${s.nombres} ${s.apellidoPaterno || s.apellido_paterno || ''}`.trim() })),
  ];

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Exportar Expediente a PDF</h1>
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
        <div className={styles.formActions}>
          <Button onClick={handleSearch} loading={loadingStudents}>Buscar Estudiantes</Button>
        </div>
        {students.length > 0 && (
          <>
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
            <div className={styles.formActions}>
              <Button onClick={handleExport} loading={isExporting} disabled={!selectedStudent}>Generar PDF</Button>
            </div>
          </>
        )}
      </div>
    </div>
  );
};

export default ExportRecord;