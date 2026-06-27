// src/features/tutors/components/StudentSelector.tsx
import { useState, useEffect } from 'react';
import SelectField from '../../../features/shared/components/SelectField/SelectField';
import { getStudentsByGradeGroup } from '../../../features/students/services/studentsApi';
import styles from '../styles/Tutors.module.css';

const getOption = (value: string, options: { value: string; label: string }[]) => {
  if (!value) return null;
  return options.find(opt => opt.value === value) || null;
};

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

interface StudentSelectorProps {
  onSelectStudent: (curp: string, nombreCompleto: string) => void;
}

export const StudentSelector = ({ onSelectStudent }: StudentSelectorProps) => {
  const [grado, setGrado] = useState('');
  const [grupo, setGrupo] = useState('');
  const [students, setStudents] = useState<any[]>([]);
  const [selectedStudent, setSelectedStudent] = useState('');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (grado && grupo) {
      setLoading(true);
      getStudentsByGradeGroup(grado, grupo)
        .then(res => {
          setStudents(res.data.data);
          setLoading(false);
        })
        .catch(() => setLoading(false));
    } else {
      setStudents([]);
    }
  }, [grado, grupo]);

  const handleGradoChange = (opt: { value: string; label: string } | null) => {
    setGrado(opt?.value || '');
    setGrupo('');
    setSelectedStudent('');
  };

  const handleGrupoChange = (opt: { value: string; label: string } | null) => {
    setGrupo(opt?.value || '');
    setSelectedStudent('');
  };

  const handleStudentChange = (opt: { value: string; label: string } | null) => {
    const curp = opt?.value || '';
    setSelectedStudent(curp);
    if (curp) {
      const student = students.find(s => s.curp === curp);
      if (student) onSelectStudent(curp, student.nombre_completo);
    }
  };

  const studentOptions = [
    { value: '', label: loading ? 'Cargando...' : 'Seleccione estudiante' },
    ...students.map(s => ({ value: s.curp, label: s.nombre_completo })),
  ];

  return (
    <div className={styles.selectorGrid}>
      <SelectField
        label="Grado"
        options={gradoOptions}
        value={getOption(grado, gradoOptions)}
        onChange={handleGradoChange}
      />
      <SelectField
        label="Grupo"
        options={grupoOptions}
        value={getOption(grupo, grupoOptions)}
        onChange={handleGrupoChange}
        isDisabled={!grado}
      />
      <SelectField
        label="Estudiante"
        options={studentOptions}
        value={getOption(selectedStudent, studentOptions)}
        onChange={handleStudentChange}
        isDisabled={!grado || !grupo || loading}
      />
    </div>
  );
};