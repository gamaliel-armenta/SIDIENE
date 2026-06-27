// src/features/dashboard/components/Sidebar.tsx
import { useState } from 'react';
import { NavLink } from 'react-router-dom';
import { 
  FiHome, 
  FiUsers, 
  FiUserPlus, 
  FiSearch, 
  FiEdit, 
  FiAlertCircle, 
  FiFolder, 
  FiDownload, 
  FiUserCheck, 
  FiPlusCircle, 
  FiRefreshCw,
  FiLogOut
} from 'react-icons/fi';
import { HiOutlineUserGroup } from 'react-icons/hi';
import { MdOutlineSchool, MdOutlineAssignment, MdAdminPanelSettings, MdOutlinePsychology } from 'react-icons/md';
import { TbFileReport } from 'react-icons/tb';
import { GiReceiveMoney, GiTeacher, GiSchoolBag } from 'react-icons/gi';
import { FaChalkboardTeacher, FaUserTie, FaHandsHelping } from 'react-icons/fa';
import styles from '../../../dashboard/pages/Dashboard.module.css';

interface SubItem {
  path: string;
  label: string;
  icon: JSX.Element;
  roles: string[];
}

interface MenuGroup {
  title: string;
  icon: JSX.Element;
  items: SubItem[];
}

// Definir grupos y sus subitems con íconos de React
const menuGroups: MenuGroup[] = [
  {
    title: 'Estudiantes',
    icon: <MdOutlineSchool size={20} />,
    items: [
      { path: '/RegisterStudents', label: 'Registrar', icon: <FiUserPlus size={18} />, roles: ['DIRECTIVO'] },
      { path: '/QueryStudents', label: 'Consultar', icon: <FiSearch size={18} />, roles: ['DIRECTIVO'] },
      { path: '/UpdateStudents', label: 'Actualizar', icon: <FiEdit size={18} />, roles: ['DIRECTIVO'] },
    ],
  },
  {
    title: 'Personal',
    icon: <FiUsers size={20} />,
    items: [
      { path: '/RegisterStaff', label: 'Registrar', icon: <FiUserPlus size={18} />, roles: ['DIRECTIVO'] },
      { path: '/QueryStaff', label: 'Consultar', icon: <FiSearch size={18} />, roles: ['DIRECTIVO'] },
      { path: '/UpdateStaff', label: 'Actualizar', icon: <FiEdit size={18} />, roles: ['DIRECTIVO'] },
    ],
  },
  {
    title: 'Incidencias',
    icon: <FiAlertCircle size={20} />,
    items: [
      { path: '/CreateIncidents', label: 'Crear', icon: <FiPlusCircle size={18} />, roles: ['PREFECTO', 'DOCENTE', 'DIRECTIVO'] },
      { path: '/ReadIncidents', label: 'Consultar', icon: <FiSearch size={18} />, roles: ['PREFECTO', 'TRABAJADOR SOCIAL', 'DIRECTIVO'] },
      { path: '/UpdateIncidents', label: 'Actualizar', icon: <FiRefreshCw size={18} />, roles: ['PREFECTO', 'DIRECTIVO'] },
    ],
  },
  {
    title: 'Expedientes',
    icon: <FiFolder size={20} />,
    items: [
      { path: '/CreateRecord', label: 'Crear', icon: <FiPlusCircle size={18} />, roles: ['PREFECTO', 'DIRECTIVO'] },
      { path: '/ViewRecord', label: 'Consultar', icon: <FiSearch size={18} />, roles: ['DIRECTIVO', 'TRABAJADOR SOCIAL', 'PREFECTO'] },
      { path: '/UpdateRecord', label: 'Actualizar', icon: <FiEdit size={18} />, roles: ['DIRECTIVO', 'TRABAJADOR SOCIAL'] },
      { path: '/ExportRecord', label: 'Exportar PDF', icon: <FiDownload size={18} />, roles: ['DIRECTIVO', 'TRABAJADOR SOCIAL'] },
    ],
  },
  {
    title: 'Tutores',
    icon: <FiUserCheck size={20} />,
    items: [
      { path: '/RegisterTutor', label: 'Registrar', icon: <FiUserPlus size={18} />, roles: ['DIRECTIVO', 'TRABAJADOR SOCIAL'] },
      { path: '/QueryTutors', label: 'Consultar', icon: <FiSearch size={18} />, roles: ['DIRECTIVO', 'TRABAJADOR SOCIAL', 'PREFECTO'] },
      { path: '/UpdateTutor', label: 'Actualizar', icon: <FiEdit size={18} />, roles: ['DIRECTIVO', 'TRABAJADOR SOCIAL'] },
      { path: '/ExportTutors', label: 'Exportar PDF', icon: <FiDownload size={18} />, roles: ['DIRECTIVO', 'TRABAJADOR SOCIAL'] },
    ],
  },
  {
    title: 'Canalizaciones',
    icon: <GiReceiveMoney size={20} />,
    items: [
      { path: '/CreateCanalizacion', label: 'Registrar', icon: <FiPlusCircle size={18} />, roles: ['TRABAJADOR SOCIAL', 'DIRECTIVO'] },
      { path: '/ReadCanalizaciones', label: 'Consultar', icon: <FiSearch size={18} />, roles: ['TRABAJADOR SOCIAL', 'DIRECTIVO'] },
      { path: '/UpdateCanalizacion', label: 'Actualizar', icon: <FiEdit size={18} />, roles: ['TRABAJADOR SOCIAL', 'DIRECTIVO'] },
      { path: '/ChannelStatus', label: 'Consultar Estatus', icon: <FiEdit size={18} />, roles: ['TRABAJADOR SOCIAL', 'DIRECTIVO'] },
    ],
  },
];

// Mapeo de roles a íconos y colores (usando tus variables CSS)
const roleConfig: Record<string, { icon: JSX.Element; colorVar: string; label: string }> = {
  DIRECTIVO: {
    icon: <FaUserTie size={24} />,
    colorVar: 'var(--primary)',
    label: 'Directivo',
  },
  PREFECTO: {
    icon: <MdAdminPanelSettings size={24} />,
    colorVar: 'var(--secondary)',
    label: 'Prefecto',
  },
  DOCENTE: {
    icon: <FaChalkboardTeacher size={24} />,
    colorVar: 'var(--accent)',
    label: 'Docente',
  },
  'TRABAJADOR SOCIAL': {
    icon: <FaHandsHelping size={24} />,
    colorVar: 'var(--accent2)',
    label: 'Trabajador Social',
  },
};

const Sidebar = () => {
  const userRole = localStorage.getItem('rol')?.toUpperCase() || '';
  const roleInfo = roleConfig[userRole] || {
    icon: <FiUsers size={24} />,
    colorVar: 'var(--gray-600)',
    label: 'Usuario',
  };

  // Estado inicial: todos los grupos cerrados (IDLE)
  const [openGroups, setOpenGroups] = useState<Record<string, boolean>>({});

  const toggleGroup = (title: string) => {
    setOpenGroups((prev) => ({ ...prev, [title]: !prev[title] }));
  };

  const handleLogout = () => {
    localStorage.clear();
    window.location.href = '/';
  };

  return (
    <aside className={styles.sidebar}>
      <div className={styles.sidebarHeader} style={{ borderBottomColor: roleInfo.colorVar }}>
        <div className={styles.roleBadge} style={{ backgroundColor: roleInfo.colorVar }}>
          <span className={styles.roleIcon}>{roleInfo.icon}</span>
          <span className={styles.roleName}>{roleInfo.label}</span>
        </div>
      </div>
      <nav className={styles.nav}>
        {/* Dashboard siempre visible */}
        <NavLink
          to="/dashboard"
          className={({ isActive }) => `${styles.navLink} ${isActive ? styles.active : ''}`}
        >
          <span className={styles.icon}><FiHome size={20} /></span>
          <span>Dashboard</span>
        </NavLink>

        {/* Grupos de modelos */}
        {menuGroups.map((group) => {
          const visibleItems = group.items.filter((item) => item.roles.includes(userRole));
          if (visibleItems.length === 0) return null;

          const isOpen = openGroups[group.title] || false;

          return (
            <div key={group.title} className={styles.group}>
              <div
                className={styles.groupHeader}
                onClick={() => toggleGroup(group.title)}
              >
                <span className={styles.icon}>{group.icon}</span>
                <span className={styles.groupTitle}>{group.title}</span>
                <span className={`${styles.chevron} ${isOpen ? styles.open : ''}`}>▼</span>
              </div>
              {isOpen && (
                <div className={styles.subNav}>
                  {visibleItems.map((item) => (
                    <NavLink
                      key={item.path}
                      to={item.path}
                      className={({ isActive }) => `${styles.subNavLink} ${isActive ? styles.active : ''}`}
                    >
                      <span className={styles.icon}>{item.icon}</span>
                      <span>{item.label}</span>
                    </NavLink>
                  ))}
                </div>
              )}
            </div>
          );
        })}
      </nav>
      <div className={styles.sidebarFooter}>
        <button onClick={handleLogout} className={styles.logoutButton}>
          <FiLogOut size={18} /> Cerrar Sesión
        </button>
      </div>
    </aside>
  );
};

export default Sidebar;