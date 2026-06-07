import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { API_BASE_URL } from '../config';
import { useAuth } from '../context/AuthContext';
import '../styles/Dashboard.css';

const SubscriptionPage = () => {
    const [showAccessModal, setShowAccessModal] = useState(false);
    const { user, activeShopId } = useAuth();
    const isAdmin = user?.role?.toLowerCase() === 'admin';
    const currentShopId = activeShopId || localStorage.getItem('shopId') || 1;
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handlePurchase = async (tariffPlanId, price) => {
        if (!isAdmin) {
            setShowAccessModal(true);
            return;
        }

        const savedUser = JSON.parse(localStorage.getItem('user') || '{}');

        // 1. Сначала ищем ID в обычном виде
        let userId = user?.id || savedUser?.id;

        // 2. Если ID нет, расшифровываем JWT-токен и достаем ID оттуда
        if (!userId && savedUser?.token) {
            try {
                // Разрезаем токен и берем среднюю часть (payload), декодируем из Base64
                const base64Url = savedUser.token.split('.')[1];
                const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
                const jsonPayload = decodeURIComponent(atob(base64).split('').map(function (c) {
                    return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
                }).join(''));

                const payload = JSON.parse(jsonPayload);

                // Ищем ID по стандартным ключам C#
                userId = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']
                    || payload['nameid']
                    || payload['sub'];

                console.log("Успешно достали ID из токена:", userId);
            } catch (e) {
                console.error("Не удалось расшифровать токен", e);
            }
        }

        console.log("Данные перед отправкой запроса:", {
            shopId: parseInt(currentShopId),
            userId: userId,
            tariffPlan: tariffPlanId,
            amount: price
        });

        if (!userId) {
            alert("Ошибка: Не удалось определить ID пользователя.");
            return;
        }

        setLoading(true);
        try {
            const response = await fetch(`${API_BASE_URL}/Payments/create-checkout`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    shopId: parseInt(currentShopId),
                    userId: parseInt(userId),
                    tariffPlan: tariffPlanId,
                    amount: price
                })
            });

            if (response.ok) {
                alert("✅ Подписка успешно активирована!");

                const currentUserString = localStorage.getItem('user');
                let updatedUser = {};
                if (currentUserString) {
                    updatedUser = JSON.parse(currentUserString);
                }

                updatedUser.tariffPlan = tariffPlanId;
                updatedUser.isSubscriptionActive = true;

                localStorage.setItem('user', JSON.stringify(updatedUser));
                localStorage.setItem('tariffPlan', tariffPlanId.toString());
                localStorage.setItem('isSubscriptionActive', 'true');

                window.location.href = '/admin';
            } else {
                const errorData = await response.json().catch(() => ({}));
                console.error("Ошибка бэкенда:", response.status, errorData);
                alert(`Не удалось инициализировать платеж. Код: ${response.status}. ${errorData.message || ''}`);
            }
        } catch (err) {
            console.error("Ошибка платежной системы:", err);
            alert("Ошибка сети");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="pricing-container" style={{ padding: '40px 20px', maxWidth: '1200px', margin: '0 auto', fontFamily: 'sans-serif' }}>
            <div className="pricing-header" style={{ textAlign: 'center', marginBottom: '50px' }}>
                <h1 style={{ color: '#2c3e50', fontSize: '2.5rem', marginBottom: '10px' }}>🚀 Развивайте свой цветочный бизнес с Albiflora</h1>
                <p style={{ color: '#7f8c8d', fontSize: '1.2rem' }}>
                    Активируйте профессиональные инструменты для оптимизации склада и увеличения выручки.
                </p>
                <div style={{ marginTop: '10px' }}>
                    <span className="status-badge" style={{ background: '#e1f5fe', color: '#0288d1', padding: '6px 12px', borderRadius: '20px' }}>
                        Настройка подписки для Магазина ID: {currentShopId}
                    </span>
                </div>
            </div>

            <div className="pricing-grid" style={{ display: 'flex', gap: '30px', justifyContent: 'center', flexWrap: 'wrap' }}>
                {/* КАРТОЧКА ТАРИФА PRO */}
                <div className="pricing-card" style={{
                    background: '#fff',
                    border: '1px solid #e0e0e0',
                    borderRadius: '16px',
                    padding: '40px 30px',
                    width: '340px',
                    boxShadow: '0 4px 6px rgba(0,0,0,0.05)',
                    display: 'flex',
                    flexDirection: 'column',
                    justifyContent: 'space-between',
                    position: 'relative'
                }}>
                    <div>
                        <h3 style={{ color: '#2c3e50', fontSize: '1.6rem', marginTop: 0 }}>🌿 Тариф "Pro"</h3>
                        <p style={{ color: '#7f8c8d', fontSize: '0.9rem' }}>Идеально для уверенного роста одной торговой точки</p>
                        <div className="price" style={{ margin: '30px 0', fontSize: '2rem', fontWeight: 'bold', color: '#2c3e50' }}>
                            10 000 ₽ <span style={{ fontSize: '1rem', color: '#7f8c8d', fontWeight: 'normal' }}>/ мес.</span>
                        </div>
                        <hr style={{ border: '0', borderTop: '1px solid #eee', margin: '20px 0' }} />
                        <ul style={{ listStyle: 'none', padding: 0, margin: 0, color: '#555', lineHeight: '2' }}>
                            <li>✅ <strong>1 подключаемый магазин</strong></li>
                            <li>✨ <strong>ИИ-прогноз умных закупок</strong></li>
                            <li>📦 Полный учет остатков и цветов</li>
                            <li>💰 Управление продажами и списаниями</li>
                            <li>📸 Интеграция с цифровой витриной</li>
                        </ul>
                    </div>
                    <button
                        disabled={loading}
                        onClick={() => handlePurchase(1, 10000)}
                        style={{
                            marginTop: '40px',
                            width: '100%',
                            padding: '14px',
                            borderRadius: '8px',
                            border: 'none',
                            background: '#2c3e50',
                            color: '#fff',
                            fontWeight: 'bold',
                            fontSize: '1rem',
                            cursor: 'pointer',
                            transition: 'background 0.2s'
                        }}
                        onMouseOver={(e) => e.target.style.background = '#34495e'}
                        onMouseOut={(e) => e.target.style.background = '#2c3e50'}
                    >
                        {loading ? 'Обработка...' : 'Активировать Pro'}
                    </button>
                </div>

                {/* КАРТОЧКА ТАРИФА VIP */}
                <div className="pricing-card vip-featured" style={{
                    background: '#fff',
                    border: '2px solid #ff69b4',
                    borderRadius: '16px',
                    padding: '40px 30px',
                    width: '340px',
                    boxShadow: '0 10px 20px rgba(255, 105, 180, 0.15)',
                    display: 'flex',
                    flexDirection: 'column',
                    justifyContent: 'space-between',
                    position: 'relative'
                }}>
                    <span style={{
                        position: 'absolute',
                        top: '-15px',
                        left: '50%',
                        transform: 'translateX(-50%)',
                        background: '#ff69b4',
                        color: '#fff',
                        padding: '4px 14px',
                        borderRadius: '20px',
                        fontSize: '0.8rem',
                        fontWeight: 'bold',
                        textTransform: 'uppercase'
                    }}>Выбор Директоров</span>

                    <div>
                        <h3 style={{ color: '#ff69b4', fontSize: '1.6rem', marginTop: 0 }}>👑 Тариф "VIP"</h3>
                        <p style={{ color: '#7f8c8d', fontSize: '0.9rem' }}>Максимальный контроль над розничной сетью</p>
                        <div className="price" style={{ margin: '30px 0', fontSize: '2rem', fontWeight: 'bold', color: '#2c3e50' }}>
                            25 000 ₽ <span style={{ fontSize: '1rem', color: '#7f8c8d', fontWeight: 'normal' }}>/ мес.</span>
                        </div>
                        <hr style={{ border: '0', borderTop: '1px solid #eee', margin: '20px 0' }} />
                        <ul style={{ listStyle: 'none', padding: 0, margin: 0, color: '#555', lineHeight: '2' }}>
                            <li>✅ <strong>До 3 магазинов в единой сети</strong></li>
                            <li>🔄 <strong>Переключение между точками в 1 клик</strong></li>
                            <li>✨ <strong>ИИ-аналитика по всей сети</strong></li>
                            <li>👥 Разделение ролей (Директор / Флористы)</li>
                            <li>📊 Консолидированные отчеты по выручке</li>
                            <li>🚀 Приоритетная поддержка 24/7</li>
                        </ul>
                    </div>
                    <button
                        disabled={loading}
                        onClick={() => handlePurchase(2, 25000)}
                        style={{
                            marginTop: '40px',
                            width: '100%',
                            padding: '14px',
                            borderRadius: '8px',
                            border: 'none',
                            background: '#ff69b4',
                            color: '#fff',
                            fontWeight: 'bold',
                            fontSize: '1rem',
                            cursor: 'pointer',
                            transition: 'background 0.2s'
                        }}
                        onMouseOver={(e) => e.target.style.background = '#e0529c'}
                        onMouseOut={(e) => e.target.style.background = '#ff69b4'}
                    >
                        {loading ? 'Обработка...' : 'Активировать VIP'}
                    </button>
                </div>
            </div>

            <div style={{
                textAlign: 'center',
                marginTop: '60px',
                padding: '30px',
                borderTop: '1px solid #eee',
                color: '#7f8c8d'
            }}>
                <p style={{ marginBottom: '15px' }}>Не готовы принять решение сейчас?</p>
                <button
                    onClick={() => navigate('/admin')}
                    style={{
                        background: 'transparent',
                        border: '1px solid #bdc3c7',
                        padding: '10px 25px',
                        borderRadius: '8px',
                        color: '#7f8c8d',
                        cursor: 'pointer',
                        fontSize: '0.9rem',
                        transition: 'all 0.2s'
                    }}
                    onMouseOver={(e) => {
                        e.target.style.background = '#f7f7f7';
                        e.target.style.borderColor = '#95a5a6';
                    }}
                    onMouseOut={(e) => {
                        e.target.style.background = 'transparent';
                        e.target.style.borderColor = '#bdc3c7';
                    }}
                >
                    Вернуться на панель управления
                </button>
            </div>

            {showAccessModal && (
                <div style={{
                    position: 'fixed',
                    top: 0,
                    left: 0,
                    width: '100%',
                    height: '100%',
                    backgroundColor: 'rgba(0, 0, 0, 0.5)',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    zIndex: 1000
                }}>
                    <div style={{
                        background: '#fff',
                        padding: '30px',
                        borderRadius: '16px',
                        width: '90%',
                        maxWidth: '400px',
                        textAlign: 'center',
                        boxShadow: '0 10px 25px rgba(0,0,0,0.2)'
                    }}>
                        <div style={{ fontSize: '3rem', marginBottom: '15px' }}>🛡️</div>
                        <h3 style={{ color: '#2c3e50', marginBottom: '15px' }}>Доступ ограничен</h3>
                        <p style={{ color: '#7f8c8d', marginBottom: '25px', lineHeight: '1.5' }}>
                            Покупка подписки доступна только администратору сети. <br />
                            Пожалуйста, свяжитесь с вашим руководителем для оформления тарифа.
                        </p>
                        <button
                            onClick={() => setShowAccessModal(false)}
                            style={{
                                background: '#2c3e50',
                                color: '#fff',
                                border: 'none',
                                padding: '12px 30px',
                                borderRadius: '8px',
                                cursor: 'pointer',
                                width: '100%'
                            }}
                        >
                            Понятно
                        </button>
                    </div>
                </div>
            )}
        </div>
    );
};

export default SubscriptionPage;