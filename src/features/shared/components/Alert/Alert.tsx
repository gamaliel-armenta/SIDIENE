// src/features/shared/components/Alert/Alert.tsx
import React, { useEffect, useState } from 'react';
import { FiCheckCircle, FiAlertCircle, FiInfo, FiXCircle, FiX } from 'react-icons/fi';
import styles from './Alert.module.css';

interface AlertProps {
  message: string;
  type: 'success' | 'error' | 'warning' | 'info';
  onClose: () => void;
  autoDismiss?: boolean;
  dismissTime?: number;
}

const iconMap = {
  success: FiCheckCircle,
  error: FiXCircle,
  warning: FiAlertCircle,
  info: FiInfo,
};

const Alert: React.FC<AlertProps> = ({
  message,
  type,
  onClose,
  autoDismiss = true,
  dismissTime = 5000,
}) => {
  const [visible, setVisible] = useState(true);
  const Icon = iconMap[type];

  useEffect(() => {
    if (autoDismiss) {
      const timer = setTimeout(() => setVisible(false), dismissTime);
      return () => clearTimeout(timer);
    }
  }, [autoDismiss, dismissTime]);

  useEffect(() => {
    if (!visible) {
      const exitTimer = setTimeout(onClose, 300);
      return () => clearTimeout(exitTimer);
    }
  }, [visible, onClose]);

  if (!visible) return null;

  return (
    <div className={`${styles.alert} ${styles[type]}`}>
      <Icon className={styles.icon} />
      <span className={styles.message}>{message}</span>
      <button onClick={() => setVisible(false)} className={styles.closeBtn}>
        <FiX size={18} />
      </button>
      {autoDismiss && <div className={styles.progressBar} style={{ animationDuration: `${dismissTime}ms` }} />}
    </div>
  );
};

export default Alert;