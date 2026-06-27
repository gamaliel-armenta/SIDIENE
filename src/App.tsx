import { lazy, Suspense } from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import ProtectedRoute from './features/shared/components/ProtectedRoute';
import AuthLayout from './layout/AuthLayout';
import PublicLayout from './layout/PublicLayout';

const Login = lazy(() => import('./features/auth/pages/Login'));
const Dashboard = lazy(() => import('./features/dashboard/pages/Dashboard'));
const RegisterStudents = lazy(() => import('./features/students/pages/RegisterStudents'));
const QueryStudents = lazy(() => import('./features/students/pages/QueryStudents'));
const UpdateStudents = lazy(() => import('./features/students/pages/UpdateStudents'));
const RegisterStaff = lazy(() => import('./features/staff/pages/RegisterStaff'));
const QueryStaff = lazy(() => import('./features/staff/pages/QueryStaff'));
const UpdateStaff = lazy(() => import('./features/staff/pages/UpdateStaff'));
const CreateIncidents = lazy(() => import('./features/incidents/pages/CreateIncidents'));
const ReadIncidents = lazy(() => import('./features/incidents/pages/ReadIncidents'));
const UpdateIncidents = lazy(() => import('./features/incidents/pages/UpdateIncidents'));
const CreateRecord = lazy(() => import('./features/records/pages/CreateRecord'));
const ExportRecord = lazy(() => import('./features/records/pages/ExportRecord'));
const UpdateRecord = lazy(() => import('./features/records/pages/UpdateRecord'));
const ViewRecord = lazy(() => import('./features/records/pages/ViewRecord'));
const RegisterTutor = lazy(() => import('./features/tutors/pages/RegisterTutor'));
const QueryTutors = lazy(() => import('./features/tutors/pages/QueryTutors'));
const UpdateTutor = lazy(() => import('./features/tutors/pages/UpdateTutor'));
const ExportTutors = lazy(() => import('./features/tutors/pages/ExportTutors'));
const CreateCanalizacion = lazy(() => import('./features/canalizaciones/pages/CreateCanalizacion'));
const ReadCanalizaciones = lazy(() => import('./features/canalizaciones/pages/ReadCanalizaciones'));
const UpdateCanalizacion = lazy(() => import('./features/canalizaciones/pages/UpdateCanalizacion'));
const CheckStatusCanalizacion = lazy(() => import('./features/canalizaciones/pages/ChannelStatus'));

// ... otras páginas

function App() {
  return (
    <BrowserRouter>
      <Suspense fallback={<div className="loading-screen">Cargando...</div>}>
        <Routes>
          {/* Ruta pública */}
          <Route element={<PublicLayout />}>
            <Route path="/" element={<Login />} />
          </Route>

          {/* Rutas protegidas (requieren login) */}
          <Route element={<ProtectedRoute />}>
            <Route element={<AuthLayout />}>
              <Route path="/dashboard" element={<Dashboard />} />
              <Route path="/RegisterStudents" element={<RegisterStudents />} />
              <Route path="/QueryStudents" element={<QueryStudents />} />
              <Route path="/UpdateStudents" element={<UpdateStudents />} />
              <Route path="/RegisterStaff" element={<RegisterStaff />} />
              <Route path="/QueryStaff" element={<QueryStaff />} />
              <Route path="/UpdateStaff" element={<UpdateStaff />} />
              <Route path="/CreateIncidents" element={<CreateIncidents />} />
              <Route path="/ReadIncidents" element={<ReadIncidents />} />
              <Route path="/UpdateIncidents" element={<UpdateIncidents />} />
              <Route path="/CreateRecord" element={<CreateRecord />} />
              <Route path="/ViewRecord" element={<ViewRecord />} />
              <Route path="/UpdateRecord" element={<UpdateRecord />} />
              <Route path="/ExportRecord" element={<ExportRecord />} />
              <Route path="/RegisterTutor" element={<RegisterTutor />} />
              <Route path="/QueryTutors" element={<QueryTutors />} />
              <Route path="/UpdateTutor" element={<UpdateTutor />} />
              <Route path="/ExportTutors" element={<ExportTutors />} />
              <Route path="/CreateCanalizacion" element={<CreateCanalizacion />} />
              <Route path="/ReadCanalizaciones" element={<ReadCanalizaciones />} />
              <Route path="/UpdateCanalizacion" element={<UpdateCanalizacion />} />
              <Route path="/ChannelStatus" element={<CheckStatusCanalizacion />} />
              {/* otras rutas protegidas */}
            </Route>
          </Route>
        </Routes>
      </Suspense>
    </BrowserRouter>
  );
}

export default App;