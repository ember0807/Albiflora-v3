import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import '../styles/Auth.css';
import { useAuth } from '../context/AuthContext';
import { API_BASE_URL } from '../config';


const LoginPage = () => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const navigate = useNavigate();
    const { login } = useAuth();

    const handleLogin = async (e) => {
        e.preventDefault();
        try {
            const response = await fetch(`${API_BASE_URL}/Auth/login`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email, password })
            });

            if (response.ok) {
                const data = await response.json();

                // СОБИРАЕМ ОБЪЕКТ ПОЛЬЗОВАТЕЛЯ
                const userData = {
                    token: data.token,
                    role: data.role,
                    shopId: data.shopId,
                    tariffPlan: data.tariffPlan,
                    isSubscriptionActive: data.isSubscriptionActive
                };

                // ПЕРЕДАЕМ В КОНТЕКСТ ОДНИМ ОБЪЕКТОМ
                login(userData);

                // Перенаправляем в зависимости от роли
                if (data.role === 'Admin') {
                    navigate('/admin');
                } else if (data.role === 'Florist') {
                    navigate('/florist');
                } else {
                    navigate('/showcase');
                }
            } else {
                alert("Неверный логин или пароль");
            }
        } catch (err) {
            console.error("Ошибка авторизации:", err);
            alert("Сервер недоступен.");
        }
    };

    return (
        <div className="auth-container">
            <div className="auth-card">
                <div className="auth-logo" onClick={() => navigate('/')} style={{ cursor: 'pointer' }}>
                    🌸 Albiflora
                </div>
                <h2 className="auth-title">Вход в систему</h2>

                <form onSubmit={handleLogin} className="auth-form">
                    <div className="input-group">
                        <label>Электронная почта</label>
                        <input
                            type="email"
                            placeholder="example@mail.ru"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />
                    </div>

                    <div className="input-group">
                        <label>Пароль</label>
                        <input
                            type="password"
                            placeholder="••••••••"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            required
                        />
                    </div>

                    <button type="submit" className="btn-auth">Войти</button>
                </form>

                <div className="auth-options">
                    {/* 3. ОЖИВЛЯЕМ КНОПКУ РЕГИСТРАЦИИ */}
                    <p>
                        Нет аккаунта?{' '}
                        <span
                            className="auth-link"
                            onClick={() => navigate('/register')}
                            style={{ cursor: 'pointer', color: '#ff69b4' }}
                        >
                            Зарегистрироваться
                        </span>
                    </p>
                    <p className="auth-link-small">Забыли пароль?</p>
                </div>
            </div>
        </div>
    );
};

export default LoginPage;
