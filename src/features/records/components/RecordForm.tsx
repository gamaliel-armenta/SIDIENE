// src/features/expedientes/components/RecordForm.tsx
import { useState, useEffect } from 'react';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import Button from '../../../features/shared/components/Button/Button';
import { getStudentsByGradeGroup } from '../../../features/students/services/studentsApi'; // mock
import styles from '../styles/Expedientes.module.css';

interface RecordFormProps {
  onSubmit: (curp: string) => void;
  isSubmitting?: boolean;
}

export const RecordForm = ({ onSubmit, isSubmitting }: RecordFormProps) => {
  const [grado, setGrado] = useState('');
  const [grupo, setGrupo] = useState('');
  const [students, setStudents] = useState<any[]>([]);
  const [selectedStudent, setSelectedStudent] = useState('');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (grado && grupo) {
      setLoading(true);
      getStudentsByGradeGroup(grado, grupo).then(res => {
        setStudents(res.data.data);
        setLoading(false);
      });
    } else {
      setStudents([]);
    }
  }, [grado, grupo]);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (selectedStudent) onSubmit(selectedStudent);
  };

  return (
    <form onSubmit={handleSubmit} className={styles.form}>
      <div className={styles.filterGrid}>
        <SelectField
          label="Grado"
          options={[
            { value: '', label: 'Seleccione grado' },
            { value: '1', label: '1°' },
            { value: '2', label: '2°' },
            { value: '3', label: '3°' },
          ]}
          value={grado}
          onChange={(e) => setGrado(e.target.value)}
        />
        <SelectField
          label="Grupo"
          options={[
            { value: '', label: 'Seleccione grupo' },
            { value: 'A', label: 'A' },
            { value: 'B', label: 'B' },
            { value: 'C', label: 'C' },
            { value: 'D', label: 'D' },
            { value: 'E', label: 'E' },
            { value: 'F', label: 'F' },
          ]}
          value={grupo}
          onChange={(e) => setGrupo(e.target.value)}
          disabled={!grado}
        />
        <SelectField
          label="Estudiante"
          options={[
            { value: '', label: loading ? 'Cargando...' : 'Seleccione estudiante' },
            ...students.map(s => ({ value: s.curp, label: `${s.nombres} ${s.apellidoPaterno}` })),
          ]}
          value={selectedStudent}
          onChange={(e) => setSelectedStudent(e.target.value)}
          disabled={!grado || !grupo || loading}
        />
      </div>
      <div className={styles.formActions}>
        <Button type="submit" loading={isSubmitting} disabled={!selectedStudent}>Crear Expediente</Button>
      </div>
    </form>
  );
};