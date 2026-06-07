import React from 'react';
import { BrowserRouter as Router, Routes, Route, useNavigate } from 'react-router-dom';
import LandingPage from './pages/LandingPage';
import LoginPage from './pages/LoginPage';
import FloristPage from './pages/FloristPage';
import ShowcasePage from './pages/ShowcasePage';
import { AuthProvider } from './context/AuthContext';
import ProtectedRoute from './components/ProtectedRoute';
import RegisterPage from './pages/RegisterPage';
import AdminPanel from './pages/AdminPanel';
import SubscriptionPage from './pages/SubscriptionPage';
import AiForecastPage from './pages/AiForecastPage';
import BouquetBuilder from './pages/BouquetBuilder';
import CartPage from './pages/CartPage';

// компонент 404 
const NotFoundPage = () => {
    const navigate = useNavigate();
    return (
        <div style={{
            display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center',
            height: '100vh', textAlign: 'center', backgroundColor: '#fcf8f9', fontFamily: 'sans-serif', padding: '20px'
        }}>
            <h1 style={{ fontSize: '6rem', color: '#ff69b4', margin: 0 }}>404</h1>
            <h2 style={{ color: '#2c3e50', marginTop: '10px' }}>Упс! Страница затерялась в оранжерее</h2>
            <p style={{ color: '#7f8c8d', maxWidth: '400px', marginBottom: '30px', lineHeight: '1.5' }}>
                Похоже, этот букет ещё не собрали, или адрес был введён с опечаткой. Давайте вернёмся на базу!
            </p>
            <button
                onClick={() => navigate('/')}
                style={{
                    padding: '12px 24px', background: '#2c3e50', color: '#fff', border: 'none',
                    borderRadius: '8px', cursor: 'pointer', fontWeight: 'bold', fontSize: '1rem'
                }}
            >
                🌸 На главную
            </button>
        </div>
    );
};

function App() {
    return (
        <AuthProvider>
            <Router>
                <Routes>
                    <Route path="/" element={<LandingPage />} />
                    <Route path="/login" element={<LoginPage />} />
                    <Route path="/register" element={<RegisterPage />} />

                    {/* Приватный роут для админа и флориста */}
                    <Route path="/florist" element={
                        <ProtectedRoute allowedRoles={['Admin', 'Florist']}>
                            <FloristPage />
                        </ProtectedRoute>
                    } />

                    {/* ДОБАВЛЯЕМ ПУТЬ К ПОДПИСКАМ (Доступно и админу, и флористу для тестов) */}
                    <Route path="/subscription" element={
                        <ProtectedRoute allowedRoles={['Admin', 'Florist']}>
                            <SubscriptionPage />
                        </ProtectedRoute>
                    } />

                    {/* Панель директора — только для роли Admin */}
                    <Route path="/admin" element={
                        <ProtectedRoute allowedRoles={['Admin']}>
                            <AdminPanel />
                        </ProtectedRoute>
                    } />

                    {/* Панель ии */}
                    <Route path="/ai-forecast" element={
                        <ProtectedRoute allowedRoles={['Admin', 'Florist']}>
                            <AiForecastPage />
                        </ProtectedRoute>
                    } />

                    {/* Витрина доступна всем, но кнопка "Назад" в ней будет зависеть от контекста */}
                    <Route path="/showcase" element={<ShowcasePage />} />

                    {/* Создание букета */}
                    <Route path="/bouquet-builder" element={<BouquetBuilder />} />

                    {/* Корзина */}
                    <Route path="/cart" element={<CartPage />} />

                    {/* Страница 404.  */}
                    <Route path="*" element={<NotFoundPage />} />
                </Routes>
            </Router>
        </AuthProvider>
    );
}

export default App;