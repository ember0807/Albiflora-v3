import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import '../styles/Navbar.css';
import logoImage from '../assets/logo3.png';

const Navbar = () => {
    const navigate = useNavigate();
    const { user, logout } = useAuth();
    console.log("Полный объект user из контекста:", user);
    const handleLogout = () => {
        logout();
        localStorage.removeItem('shopId');
        navigate('/');
    };

    return (
        <nav className="navbar">
            <div className="logo" onClick={() => navigate('/')} style={{ cursor: 'pointer' }}>
                <img src={logoImage} alt="Albiflora Logo" className="navbar-logo-img" />
            </div>

            <div className="nav-buttons">
                {/* ОБЩИЕ КНОПКИ ДЛЯ ВСЕХ */}
                <button className="btn-nav-item" onClick={() => navigate('/')}>
                    🏠 Главная
                </button>
                <button className="btn-nav-item" onClick={() => navigate('/cart')}>
                    🛒 Корзина
                </button>

                {/* Если пользователь ГОСТЬ */}
                {!user && (
                    <>
                        <button className="btn-login" onClick={() => navigate('/login')}>Вход</button>
                        <button className="btn-register" onClick={() => navigate('/register')}>Регистрация</button>
                    </>
                )}

                {/* Если пользователь АВТОРИЗОВАН */}
                {user && (
                    <>
                        <button className="btn-nav-item" onClick={() => navigate('/showcase')}>
                            🏪 Витрина
                        </button>

                        {/* Кнопки Директора */}
                        {user.role?.toLowerCase() === 'admin' && (
                            <>
                                <button className="btn-nav-admin" onClick={() => navigate('/admin')}>
                                    👑 Панель Директора
                                </button>
                                <button className="btn-nav-item" onClick={() => navigate('/florist')}>
                                    📦 Склад
                                </button>
                            </>
                        )}

                        {/* Кнопки Флориста */}
                        {user.role?.toLowerCase() === 'florist' && (
                            <button className="btn-nav-item" onClick={() => navigate('/florist')}>
                                💐 Мой Склад
                            </button>
                        )}

                        {/* Кнопка ВЫХОД с отображением почты */}
                        <button className="btn-logout" onClick={handleLogout} style={{ marginLeft: '10px' }}>
                            Выйти
                        </button>
                    </>
                )}
            </div>
        </nav>
    );
};

export default Navbar;