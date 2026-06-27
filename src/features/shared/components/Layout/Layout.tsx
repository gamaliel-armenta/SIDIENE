// layouts/AuthLayout.tsx
import { Outlet } from 'react-router-dom';
import Header from '../Header/Header';
import Footer from '../Footer/Footer';
import styles from './Layout.module.css';

const AuthLayout = () => {
  return (
    <div className={styles.authLayout}>
      <Header />
      <main className={styles.main}>
        <div className={styles.glassContainer}>
          <Outlet />
        </div>
      </main>
      <Footer />
    </div>
  );
};

export default AuthLayout;