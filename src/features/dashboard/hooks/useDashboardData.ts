// src/features/dashboard/hooks/useDashboardData.ts
import { useEffect, useState } from 'react';
import apiClient from '../../shared/services/apiClient';

interface DashboardMetrics {
  totalStudents: number;
  totalIncidents: number;
  pendingAgreements: number;
  pendingIncidents: number;
}

interface RecentActivity {
  id: number;
  studentName: string;
  incidentType: string;
  date: string;
}

interface PendingTask {
  id: number;
  description: string;
  dueDate: string;
}

export const useDashboardData = () => {
  const [metrics, setMetrics] = useState<DashboardMetrics>({
    totalStudents: 0,
    totalIncidents: 0,
    pendingAgreements: 0,
    pendingIncidents: 0,
  });
  const [recentActivities, setRecentActivities] = useState<RecentActivity[]>([]);
  const [pendingTasks, setPendingTasks] = useState<PendingTask[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchData = async () => {
      try {
        setLoading(true);
        // Ejemplo de llamadas a tu API .NET (ajusta los endpoints según tu backend)
        const [studentsRes, incidentsRes, agreementsRes] = await Promise.all([
          apiClient.get('/students?page=1&limit=1'), // solo para contar
          apiClient.get('/incidences'),
          apiClient.get('/acuerdos?estatus=ABIERTO'),
        ]);

        const totalStudents = studentsRes.data.count || 0;
        const totalIncidents = incidentsRes.data.count || 0;
        const pendingAgreements = agreementsRes.data.count || 0;

        // Suponiendo que tienes un endpoint para incidencias pendientes (estado = PENDIENTE)
        const pendingIncidentsRes = await apiClient.get('/incidences?estado=PENDIENTE');
        const pendingIncidents = pendingIncidentsRes.data.count || 0;

        setMetrics({
          totalStudents,
          totalIncidents,
          pendingAgreements,
          pendingIncidents,
        });

        // Actividad reciente (últimas 5 incidencias)
        const recent = (incidentsRes.data.data || []).slice(0, 5).map((inc: any) => ({
          id: inc.id_incidencia,
          studentName: inc.nombre_estudiante || 'Estudiante',
          incidentType: inc.motivo,
          date: new Date(inc.fecha).toLocaleDateString(),
        }));
        setRecentActivities(recent);

        // Tareas pendientes (ej. acuerdos abiertos)
        const tasks = (agreementsRes.data.data || []).map((ag: any) => ({
          id: ag.id_acuerdo,
          description: ag.descripcion,
          dueDate: new Date(ag.fecha_creacion).toLocaleDateString(),
        }));
        setPendingTasks(tasks);

      } catch (err: any) {
        console.error('Error fetching dashboard data:', err);
        setError(err.message || 'Error al cargar datos');
        // Datos mock mientras tanto
        setMetrics({
          totalStudents: 120,
          totalIncidents: 45,
          pendingAgreements: 12,
          pendingIncidents: 8,
        });
        setRecentActivities([
          { id: 1, studentName: 'Juan Pérez', incidentType: 'Falta de respeto', date: '12/05/2025' },
          { id: 2, studentName: 'Ana López', incidentType: 'Tarea no entregada', date: '11/05/2025' },
        ]);
        setPendingTasks([
          { id: 1, description: 'Reunión con padres de Juan Pérez', dueDate: '15/05/2025' },
          { id: 2, description: 'Enviar reporte a Trabajo Social', dueDate: '16/05/2025' },
        ]);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  return { metrics, recentActivities, pendingTasks, loading, error };
};