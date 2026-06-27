// src/layouts/AuthLayout.tsx
import { Outlet } from 'react-router-dom';
import Header from '../features/shared/components/Header/Header';        // Tu componente Header existente o nuevo
import Footer from '../features/shared/components/Footer/Footer';        // Tu componente Footer
import styles from './Layout.module.css';

const AuthLayout = () => {
  return (
    <div className={styles.authLayout}>
      <Header />
      <main className={styles.authMain}>
        <div className={styles.glassContainer}>
          <Outlet />
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default AuthLayout;