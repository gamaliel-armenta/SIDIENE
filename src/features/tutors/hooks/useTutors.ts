// src/features/tutors/hooks/useTutors.ts
import { useState, useCallback } from 'react';
import { tutorsApi } from '../services/tutorsApi';
import type { Tutor, TutorQueryParams } from '../types';

export const useTutors = () => {
  const [tutors, setTutors] = useState<Tutor[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchAll = useCallback(async (params: TutorQueryParams) => {
    setLoading(true);
    setError(null);
    try {
      const res = await tutorsApi.getAll(params);
      setTutors(res.data.data);
    } catch (err: any) {
      setError(err.message || 'Error al cargar tutores');
    } finally {
      setLoading(false);
    }
  }, []);

  const fetchByStudent = useCallback(async (curpEstudiante: string) => {
    setLoading(true);
    try {
      const res = await tutorsApi.getByStudentCurp(curpEstudiante);
      setTutors(res.data.data);
      return res.data.data;
    } catch (err: any) {
      setError(err.message);
      return [];
    } finally {
      setLoading(false);
    }
  }, []);

  const getByCurp = useCallback(async (curp: string): Promise<Tutor | null> => {
    setLoading(true);
    try {
      const res = await tutorsApi.getByCurp(curp);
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
      const res = await tutorsApi.create(data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al registrar tutor');
    } finally {
      setLoading(false);
    }
  }, []);

  const update = useCallback(async (curp: string, data: any) => {
    setLoading(true);
    try {
      const res = await tutorsApi.update(curp, data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al actualizar tutor');
    } finally {
      setLoading(false);
    }
  }, []);

  const remove = useCallback(async (curp: string) => {
    setLoading(true);
    try {
      const res = await tutorsApi.delete(curp);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al eliminar tutor');
    } finally {
      setLoading(false);
    }
  }, []);

  return { tutors, loading, error, fetchAll, fetchByStudent, getByCurp, create, update, remove };
};