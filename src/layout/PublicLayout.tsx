// src/layouts/PublicLayout.tsx
import { Outlet } from 'react-router-dom';
import styles from './Layout.module.css';

const PublicLayout = () => {
  return (
    <div className={styles.publicLayout}>
      <main className={styles.main}>
        <Outlet />
      </main>
    </div>
  );
};

export default PublicLayout;