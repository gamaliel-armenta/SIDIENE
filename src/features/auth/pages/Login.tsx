import React from 'react';
import { motion } from 'framer-motion';
import Alert from '../../../features/shared/components/Alert/Alert';
import LoginForm from '../components/LoginForm';
import { useLogin } from '../hooks/useLogin';
import styles from './Login.module.css';

// Imagen de la escuela (difuminada)
import schoolBackground from '../../shared/icons/ignacio.png'; // Cambia por la ruta real
import logoEsc from '../../../assets/Tecnica 56.svg';
import gobSon from '../../../assets/GobSonora.svg';

const Login: React.FC = () => {
  const {
    telefono,
    setTelefono,
    contrasenia,
    setContrasenia,
    alert,
    setAlert,
    isSubmitting,
    handleSubmit,
  } = useLogin();

  return (
    <div className={styles.container}>
      {/* Columna izquierda - Branding con imagen difuminada */}
      <div className={styles.brandColumn}>
        <img src={schoolBackground} alt="Escuela" className={styles.schoolImage} />
        <div className={styles.overlay}></div>
        <div className={styles.brandContent}>
          <div className={styles.logosContainer}>
            <img src={logoEsc} alt="Logo Técnica 56" className={styles.logoLeft} />
            <img src={gobSon} alt="Logo Gobierno de Sonora" className={styles.logoRight} />
          </div>
          <h1 className={styles.projectName}>Proyecto SIDIENE</h1>
          <p className={styles.fullName}>
            Sistema de Digitalización de Expedientes e Incidencias para la Nueva Escuela
          </p>
        </div>
      </div>

      {/* Columna derecha - Formulario */}
      <div className={styles.formColumn}>
        <motion.div
          className={styles.glassCard}
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.5 }}
        >
          <h1 className={styles.title}>Iniciar Sesión</h1>
          <p className={styles.subtitle}>Accede al sistema con tus credenciales</p>

          {alert && (
            <Alert
              message={alert.message}
              type={alert.type}
              onClose={() => setAlert(null)}
            />
          )}

          <LoginForm
            telefono={telefono}
            setTelefono={setTelefono}
            contrasenia={contrasenia}
            setContrasenia={setContrasenia}
            isSubmitting={isSubmitting}
            onSubmit={handleSubmit}
          />

          <div className={styles.footer}>
            <p>Proyecto SIDIENE - 2025 ©</p>
          </div>
        </motion.div>
      </div>
    </div>
  );
};

export default Login;