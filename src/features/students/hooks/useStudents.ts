// src/features/students/hooks/useStudents.ts
import { useState, useCallback } from 'react';
import { studentsApi } from '../services/studentsApi';
import type { Student, StudentQueryParams } from '../types/index';

export const useStudents = () => {
  const [students, setStudents] = useState<Student[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchAll = useCallback(async (params: StudentQueryParams) => {
    setLoading(true);
    setError(null);
    try {
      const res = await studentsApi.getAll(params);
      setStudents(res.data.data);
    } catch (err: any) {
      setError(err.message || 'Error al cargar estudiantes');
    } finally {
      setLoading(false);
    }
  }, []);

  const getByCurp = useCallback(async (curp: string): Promise<Student | null> => {
    setLoading(true);
    try {
      const res = await studentsApi.getByCurp(curp);
      return res.data.data;
    } catch (err: any) {   // ← corregido
      setError(err.message || 'Estudiante no encontrado');
      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  const create = useCallback(async (data: any) => {
    setLoading(true);
    try {
      const res = await studentsApi.create(data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al registrar');
    } finally {
      setLoading(false);
    }
  }, []);

  const update = useCallback(async (curp: string, data: any) => {
    setLoading(true);
    try {
      const res = await studentsApi.update(curp, data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al actualizar');
    } finally {
      setLoading(false);
    }
  }, []);

  return { students, loading, error, fetchAll, getByCurp, create, update };
};