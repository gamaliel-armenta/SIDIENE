// src/features/incidents/hooks/useIncidents.ts
import { useState, useCallback } from 'react';
import { incidentsApi } from '../services/incidentsApi';
import type { Incident, IncidentQueryParams } from '../types/index';

export const useIncidents = () => {
  const [incidents, setIncidents] = useState<Incident[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchAll = useCallback(async (params: IncidentQueryParams) => {
    setLoading(true);
    setError(null);
    try {
      const res = await incidentsApi.getAll(params);
      setIncidents(res.data.data);
    } catch (err: any) {
      setError(err.message || 'Error al cargar incidencias');
    } finally {
      setLoading(false);
    }
  }, []);

  const fetchById = useCallback(async (id: number): Promise<Incident | null> => {
    setLoading(true);
    try {
      const res = await incidentsApi.getById(id);
      return res.data.data;
    } catch {
      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  const create = useCallback(async (data: any) => {
    setLoading(true);
    try {
      const res = await incidentsApi.create(data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al registrar');
    } finally {
      setLoading(false);
    }
  }, []);

  const update = useCallback(async (id: number, data: any) => {
    setLoading(true);
    try {
      const res = await incidentsApi.update(id, data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al actualizar');
    } finally {
      setLoading(false);
    }
  }, []);

  return { incidents, loading, error, fetchAll, fetchById, create, update };
};