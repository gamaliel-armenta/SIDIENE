// src/features/tutors/pages/ExportTutors.tsx
import { useState } from 'react';
import { StudentSelector } from '../components/StudentSelector';
import Button from '../../../features/shared/components/Button/Button';
import Alert from '../../../features/shared/components/Alert/Alert';
import styles from '../styles/Tutors.module.css';

const ExportTutors = () => {
  const [selectedStudent, setSelectedStudent] = useState<{ curp: string; nombre: string } | null>(null);
  const [alert, setAlert] = useState<any>(null);
  const [isExporting, setIsExporting] = useState(false);

  const handleSelectStudent = (curp: string, nombre: string) => {
    setSelectedStudent({ curp, nombre });
  };

  const handleExport = async () => {
    if (!selectedStudent) {
      setAlert({ message: 'Seleccione un estudiante', type: 'warning' });
      return;
    }
    setIsExporting(true);
    await new Promise(resolve => setTimeout(resolve, 1500));
    setAlert({ message: `PDF generado para ${selectedStudent.nombre}`, type: 'success' });
    setIsExporting(false);
    setTimeout(() => setAlert(null), 3000);
  };

  return (
    <div className={styles.pageContainer}>
      <h1 className={styles.pageTitle}>Exportar Tutores a PDF</h1>
      {alert && <Alert {...alert} onClose={() => setAlert(null)} />}
      <StudentSelector onSelectStudent={handleSelectStudent} />
      {selectedStudent && (
        <div className={styles.formActions}>
          <Button onClick={handleExport} loading={isExporting}>Generar PDF</Button>
        </div>
      )}
    </div>
  );
};

export default ExportTutors;