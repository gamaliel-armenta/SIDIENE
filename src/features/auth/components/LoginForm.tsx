// src/features/auth/components/LoginForm.tsx
import React from 'react';
import InputField from '../../../features/shared/components/InputField/InputField';
import Button from '../../../features/shared/components/Button/Button';
import styles from './LoginForm.module.css'; // usaremos CSS modules con las variables

interface LoginFormProps {
  telefono: string;
  setTelefono: (value: string) => void;
  contrasenia: string;
  setContrasenia: (value: string) => void;
  isSubmitting: boolean;
  onSubmit: (e: React.FormEvent) => void;
}

const LoginForm: React.FC<LoginFormProps> = ({
  telefono,
  setTelefono,
  contrasenia,
  setContrasenia,
  isSubmitting,
  onSubmit,
}) => {
  return (
    <form onSubmit={onSubmit} className={styles.form}>
      <InputField
        label="Teléfono"
        type="tel"
        placeholder="Ingresa tu teléfono"
        value={telefono}
        onChange={(e) => setTelefono(e.target.value)}
        disabled={isSubmitting}
        required
      />
      <InputField
        label="Contraseña"
        type="password"
        placeholder="Ingresa tu contraseña"
        value={contrasenia}
        onChange={(e) => setContrasenia(e.target.value)}
        disabled={isSubmitting}
        required
      />
      <Button type="submit" loading={isSubmitting} fullWidth>
        {isSubmitting ? 'Iniciando sesión...' : 'Iniciar Sesión'}
      </Button>
    </form>
  );
};

export default LoginForm;