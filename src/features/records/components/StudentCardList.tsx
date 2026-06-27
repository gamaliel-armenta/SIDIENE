// src/features/expedientes/components/StudentCardList.tsx
import styles from '../styles/Expedientes.module.css';

interface Student {
  curp: string;
  nombres: string;
  apellido_paterno: string;
  expediente_count: number;
}

interface StudentCardListProps {
  students: Student[];
  selectedStudentCurp: string | null;
  onSelectStudent: (curp: string) => void;
}

export const StudentCardList = ({ students, selectedStudentCurp, onSelectStudent }: StudentCardListProps) => {
  return (
    <div className={styles.studentCardContainer}>
      {students.map((student) => (
        <div
          key={student.curp}
          className={`${styles.studentCard} ${selectedStudentCurp === student.curp ? styles.selectedCard : ''}`}
          onClick={() => onSelectStudent(student.curp)}
        >
          <p className={styles.studentName}>
            {student.nombres} {student.apellido_paterno}
          </p>
          <div className={styles.badge}>{student.expediente_count} incidencias</div>
        </div>
      ))}
    </div>
  );
};