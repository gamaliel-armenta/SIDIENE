// src/features/shared/components/SelectField/SelectField.tsx
import React from 'react';
import Select from 'react-select';
import type { StylesConfig } from 'react-select';
import styles from './SelectField.module.css';

interface Option {
  value: string;
  label: string;
}

interface SelectFieldProps {
  label?: string;
  error?: string;
  options: Option[];
  placeholder?: string;
  isDisabled?: boolean;
  isLoading?: boolean;
  isClearable?: boolean;
  isSearchable?: boolean;
  value?: Option | null;
  onChange?: (option: Option | null) => void;
  id?: string;
  defaultValue?: Option | null;
}

const customStyles: StylesConfig<Option, false> = {
  control: (provided, state) => ({
    ...provided,
    backgroundColor: 'rgba(255, 255, 255, 0.8)',
    border: state.isFocused ? '2px solid var(--primary)' : '1px solid var(--gray-300)',
    borderRadius: 'var(--radius-md)',
    boxShadow: state.isFocused ? 'var(--shadow-sm)' : 'none',
    minHeight: '46px',
    '&:hover': {
      borderColor: 'var(--accent2)',
    },
    fontFamily: 'var(--font-sans)',
    backdropFilter: 'blur(4px)',
  }),
  option: (provided, state) => ({
    ...provided,
    backgroundColor: state.isSelected
      ? 'var(--primary)'
      : state.isFocused
      ? 'rgba(137, 21, 71, 0.08)'
      : 'transparent',
    color: state.isSelected ? 'white' : 'var(--gray-700)',
    fontFamily: 'var(--font-sans)',
    '&:active': {
      backgroundColor: 'var(--primary-dark)',
      color: 'white',
    },
  }),
  menu: (provided) => ({
    ...provided,
    backgroundColor: 'rgba(255, 255, 255, 0.95)',
    backdropFilter: 'blur(8px)',
    borderRadius: 'var(--radius-md)',
    boxShadow: 'var(--shadow-lg)',
    border: '1px solid var(--border-glass)',
    zIndex: 20,
  }),
  singleValue: (provided) => ({
    ...provided,
    color: 'var(--gray-800)',
  }),
  placeholder: (provided) => ({
    ...provided,
    color: 'var(--gray-500)',
  }),
  indicatorSeparator: (provided) => ({
    ...provided,
    backgroundColor: 'var(--gray-300)',
  }),
  dropdownIndicator: (provided) => ({
    ...provided,
    color: 'var(--primary)',
    '&:hover': {
      color: 'var(--accent2)',
    },
  }),
};

const SelectField: React.FC<SelectFieldProps> = ({
  label,
  error,
  options,
  id,
  ...props
}) => {
  const selectId = id || label?.toLowerCase().replace(/\s/g, '-');

  return (
    <div className={styles.wrapper}>
      {label && (
        <label htmlFor={selectId} className={styles.label}>
          {label}
        </label>
      )}
      <Select
        inputId={selectId}
        options={options}
        styles={customStyles}
        classNamePrefix="react-select"
        {...props}
      />
      {error && <span className={styles.errorMessage}>{error}</span>}
    </div>
  );
};

export default SelectField;