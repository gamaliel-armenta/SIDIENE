// src/features/staff/hooks/useStaff.ts
import { useState, useCallback } from 'react';
import { staffApi } from '../services/staffApi';
import type { Staff, StaffQueryParams } from '../types/index';

export const useStaff = () => {
  const [staffList, setStaffList] = useState<Staff[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchAll = useCallback(async (params: StaffQueryParams) => {
    setLoading(true);
    setError(null);
    try {
      const res = await staffApi.getAll(params);
      setStaffList(res.data.data);
    } catch (err: any) {
      setError(err.message || 'Error al cargar personal');
    } finally {
      setLoading(false);
    }
  }, []);

  const getByCurp = useCallback(async (curp: string): Promise<Staff | null> => {
    setLoading(true);
    try {
      const res = await staffApi.getByCurp(curp);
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
      const res = await staffApi.create(data);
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
      const res = await staffApi.update(curp, data);
      return res.data;
    } catch (err: any) {
      throw new Error(err.response?.data?.message || 'Error al actualizar');
    } finally {
      setLoading(false);
    }
  }, []);

  return { staffList, loading, error, fetchAll, getByCurp, create, update };
};