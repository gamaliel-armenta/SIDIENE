// src/features/auth/hooks/useLogin.ts
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import apiClient from '../../../features/shared/services/apiClient';

export const useLogin = () => {
  const navigate = useNavigate();
  const [telefono, setTelefono] = useState('');
  const [contrasenia, setContrasenia] = useState('');
  const [alert, setAlert] = useState<{ message: string; type: 'success' | 'error' | 'warning' } | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setAlert(null);
    setIsSubmitting(true);
    try {
      const response = await apiClient.post('/auth/login', { telefono, contrasenia });
      if (response.data.success) {
        localStorage.setItem('token', response.data.token);
        localStorage.setItem('rol', response.data.user.rol);
        localStorage.setItem('nombreCompleto', `${response.data.user.nombres} ${response.data.user.apellidoPaterno}`);
        localStorage.setItem('curp', response.data.user.curp);
        setAlert({ message: 'Inicio de sesión exitoso. Redirigiendo...', type: 'success' });
        setTimeout(() => navigate('/dashboard'), 1500);
      } else {
        setAlert({ message: response.data.message || 'Credenciales incorrectas', type: 'error' });
      }
    } catch (error: any) {
      const mensaje = error.response?.data?.message || 'Error de conexión con el servidor';
      setAlert({ message: mensaje, type: 'error' });
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    telefono,
    setTelefono,
    contrasenia,
    setContrasenia,
    alert,
    setAlert,
    isSubmitting,
    handleSubmit,
  };
};