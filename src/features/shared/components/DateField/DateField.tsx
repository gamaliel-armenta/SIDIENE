// src/features/shared/components/DateField/DateField.tsx
import React from 'react';
import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';
import styles from './DateField.module.css';

interface DateFieldProps {
  label?: string;
  selected: Date | null;
  onChange: (date: Date | null) => void;
  placeholderText?: string;
  error?: string;
  disabled?: boolean;
  minDate?: Date;
  maxDate?: Date;
  showYearPicker?: boolean;
  dateFormat?: string;
}

const DateField: React.FC<DateFieldProps> = ({
  label,
  selected,
  onChange,
  placeholderText = 'Selecciona una fecha',
  error,
  disabled = false,
  minDate,
  maxDate,
  showYearPicker = false,
  dateFormat = 'dd/MM/yyyy',
}) => {
  const id = React.useId();

  return (
    <div className={styles.wrapper}>
      {label && (
        <label htmlFor={id} className={styles.label}>
          {label}
        </label>
      )}
      <DatePicker
        id={id}
        selected={selected}
        onChange={onChange}
        placeholderText={placeholderText}
        disabled={disabled}
        minDate={minDate}
        maxDate={maxDate}
        showYearPicker={showYearPicker}
        dateFormat={dateFormat}
        className={`${styles.dateInput} ${error ? styles.error : ''}`}
        calendarClassName={styles.calendar}
        wrapperClassName={styles.wrapperClassName}
      />
      {error && <span className={styles.errorMessage}>{error}</span>}
    </div>
  );
};

export default DateField;