// src/features/canalizaciones/hooks/useCanalizaciones.ts

import { useState, useCallback } from 'react';
import { canalizacionesApi } from '../services/canalizacionesApi';
import type { Canalizacion, CreateCanalizacionDto, CanalizacionQueryParams } from '../types';

export const useCanalizaciones = () => {
  const [canalizaciones, setCanalizaciones] = useState<Canalizacion[]>([]);
  const [canalizacion, setCanalizacion] = useState<Canalizacion | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Obtener listado con filtros
  const fetchAll = useCallback(async (params: CanalizacionQueryParams) => {
    setLoading(true);
    setError(null);
    try {
      const res = await canalizacionesApi.getAll(params);
      setCanalizaciones(res.data.data);
    } catch (err: any) {
      setError(err.message || 'Error al cargar canalizaciones');
    } finally {
      setLoading(false);
    }
  }, []);

  // Obtener una canalización por ID
  const fetchById = useCallback(async (id: number) => {
    setLoading(true);
    try {
      const res = await canalizacionesApi.getById(id);
      setCanalizacion(res.data.data);
      return res.data.data;
    } catch (err: any) {
      setError(err.message);
      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  // Crear una canalización
  const createCanalizacion = useCallback(async (data: CreateCanalizacionDto) => {
    setLoading(true);
    setError(null);
    try {
      const res = await canalizacionesApi.create(data);
      // Refrescar la lista automáticamente podría no ser necesario si usamos una actualización optimista.
      // Para mantener los datos sincronizados, es mejor llamar a fetchAll después.
      return res.data;
    } catch (err: any) {
      throw new Error(err.message || 'Error al crear la canalización');
    } finally {
      setLoading(false);
    }
  }, []);

  // Actualizar una canalización
  const updateCanalizacion = useCallback(async (id: number, data: any) => {
    setLoading(true);
    try {
      const res = await canalizacionesApi.update(id, data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.message || 'Error al actualizar la canalización');
    } finally {
      setLoading(false);
    }
  }, []);

  return {
    canalizaciones,
    canalizacion,
    loading,
    error,
    fetchAll,
    fetchById,
    createCanalizacion,
    updateCanalizacion,
  };
};