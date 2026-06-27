// src/features/expedientes/hooks/useExpedientes.ts
import { useState, useCallback } from 'react';
import { expedientesApi } from '../services/expedientesApi';
import type { Expediente, AddAcuerdoDto } from '../types';

export const useExpedientes = () => {
  const [expediente, setExpediente] = useState<Expediente | null>(null);
  const [students, setStudents] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchByStudent = useCallback(async (curp: string) => {
    setLoading(true);
    setError(null);
    try {
      const data = await expedientesApi.getByStudent(curp);
      setExpediente(data);
    } catch (err: any) {
      setError(err.message || 'Error al cargar expediente');
    } finally {
      setLoading(false);
    }
  }, []);

const fetchStudentsWithExpediente = useCallback(async (grado: string, grupo: string) => {
  setLoading(true);
  try {
    const res = await expedientesApi.getStudentsWithExpediente(grado, grupo);
    setStudents(res.data);  // ← ahora res.data es el array de estudiantes
  } catch (err: any) {
    setError(err.message);
  } finally {
    setLoading(false);
  }
}, []);

  const createExpediente = useCallback(async (idEstudiante: string) => {
    setLoading(true);
    try {
      const data = await expedientesApi.create({ id_estudiante: idEstudiante });
      setExpediente(data);
      return data;
    } catch (err: any) {
      throw new Error(err.message);
    } finally {
      setLoading(false);
    }
  }, []);

  const addAcuerdo = useCallback(async (idIncidencia: number, data: AddAcuerdoDto) => {
    setLoading(true);
    try {
      const nuevo = await expedientesApi.addAcuerdo(idIncidencia, data);
      // Actualizar el expediente localmente si existe
      if (expediente) {
        const incidencia = expediente.incidencias.find(i => i.id_incidencia === idIncidencia);
        if (incidencia) incidencia.acuerdos.push(nuevo);
        setExpediente({ ...expediente });
      }
      return nuevo;
    } catch (err: any) {
      throw new Error(err.message);
    } finally {
      setLoading(false);
    }
  }, [expediente]);

  return {
    expediente,
    students,
    loading,
    error,
    fetchByStudent,
    fetchStudentsWithExpediente,
    createExpediente,
    addAcuerdo,
  };
};