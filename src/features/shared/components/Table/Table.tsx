// src/features/shared/components/Table/GenericTable.tsx
import { motion } from 'framer-motion';
import styles from './Table.module.css';
import React from 'react';

// Interfaces incluidas directamente
interface ColumnDef<T> {
  key: keyof T | string;
  header: string;
  render?: (item: T) => React.ReactNode;
  className?: string;
}

interface GenericTableProps<T> {
  data: T[];
  columns: ColumnDef<T>[];
  keyExtractor: (item: T) => string | number;
  onRowClick?: (item: T) => void;
  isLoading?: boolean;
  emptyMessage?: string;
}

export const Table = <T,>({
  data,
  columns,
  keyExtractor,
  onRowClick,
  isLoading = false,
  emptyMessage = 'No hay datos para mostrar',
}: GenericTableProps<T>) => {
  if (isLoading) {
    return <div className={styles.loading}>Cargando...</div>;
  }

  if (!data.length) {
    return <div className={styles.empty}>{emptyMessage}</div>;
  }

  return (
    <div className={styles.tableWrapper}>
      <motion.table
        className={styles.table}
        initial={{ opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.3 }}
      >
        <thead>
          <tr>
            {columns.map((col) => (
              <th key={col.key.toString()} className={col.className}>
                {col.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {data.map((item) => (
            <motion.tr
              key={keyExtractor(item)}
              className={onRowClick ? styles.clickableRow : ''}
              onClick={() => onRowClick?.(item)}
              whileHover={onRowClick ? { backgroundColor: 'rgba(137,21,71,0.05)' } : {}}
            >
              {columns.map((col) => (
                <td key={col.key.toString()} className={col.className}>
                  {col.render ? col.render(item) : (item[col.key as keyof T] as React.ReactNode)}
                </td>
              ))}
            </motion.tr>
          ))}
        </tbody>
      </motion.table>
    </div>
  );
};