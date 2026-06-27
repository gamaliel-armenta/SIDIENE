// src/features/shared/components/PDFViewer/PDFViewer.tsx
import { useState } from 'react';
import { Document, Page, pdfjs } from 'react-pdf';
import 'react-pdf/dist/esm/Page/AnnotationLayer.css';
import 'react-pdf/dist/esm/Page/TextLayer.css';
import styles from './PDFViewer.module.css';

// Configura el worker de PDF.js (necesario para react-pdf)
pdfjs.GlobalWorkerOptions.workerSrc = `//cdnjs.cloudflare.com/ajax/libs/pdf.js/${pdfjs.version}/pdf.worker.min.js`;

interface PDFViewerProps {
  file: string | File | null;
  onLoadError?: (error: Error) => void;
}

const PDFViewer: React.FC<PDFViewerProps> = ({ file, onLoadError }) => {
  const [numPages, setNumPages] = useState<number | null>(null);
  const [pageNumber, setPageNumber] = useState(1);
  const [scale, setScale] = useState(1);

  const onDocumentLoadSuccess = ({ numPages }: { numPages: number }) => {
    setNumPages(numPages);
    setPageNumber(1);
  };

  const goToPrevPage = () => setPageNumber((prev) => Math.max(prev - 1, 1));
  const goToNextPage = () => setPageNumber((prev) => (numPages ? Math.min(prev + 1, numPages) : prev));
  const zoomIn = () => setScale((prev) => Math.min(prev + 0.2, 2.5));
  const zoomOut = () => setScale((prev) => Math.max(prev - 0.2, 0.5));

  if (!file) return <div className={styles.empty}>No hay PDF seleccionado</div>;

  return (
    <div className={styles.container}>
      <div className={styles.toolbar}>
        <button onClick={goToPrevPage} disabled={pageNumber <= 1} className={styles.toolbarButton}>
          ◀ Anterior
        </button>
        <span className={styles.pageInfo}>
          Página {pageNumber} de {numPages || '?'}
        </span>
        <button onClick={goToNextPage} disabled={pageNumber >= (numPages || 0)} className={styles.toolbarButton}>
          Siguiente ▶
        </button>
        <div className={styles.zoomControls}>
          <button onClick={zoomOut} className={styles.toolbarButton}>-</button>
          <span>{Math.round(scale * 100)}%</span>
          <button onClick={zoomIn} className={styles.toolbarButton}>+</button>
        </div>
      </div>
      <div className={styles.documentContainer}>
        <Document
          file={file}
          onLoadSuccess={onDocumentLoadSuccess}
          onLoadError={onLoadError}
          loading={<div className={styles.loading}>Cargando PDF...</div>}
          error={<div className={styles.error}>Error al cargar el PDF</div>}
        >
          <Page
            pageNumber={pageNumber}
            scale={scale}
            renderTextLayer={true}
            renderAnnotationLayer={true}
            className={styles.page}
          />
        </Document>
      </div>
    </div>
  );
};

export default PDFViewer;