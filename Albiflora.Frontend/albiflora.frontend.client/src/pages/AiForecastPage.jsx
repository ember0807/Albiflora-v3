import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { API_BASE_URL } from '../config';
import { useAuth } from '../context/AuthContext';
import Navbar from '../components/Navbar';
import '../styles/AiForecast.css';

const AiForecastPage = () => {
    const navigate = useNavigate();

    // 1. Достаем данные пользователя из контекста авторизации
    const { activeShopId, user } = useAuth();

    // Вычисляем флаг доступа: проверяем план и активность подписки директора
    const hasAiAccess = user?.tariffPlan >= 1 && user?.isSubscriptionActive;

    const currentShopId = activeShopId || localStorage.getItem('shopId') || 1;

    const [aiData, setAiData] = useState(null);
    const [loading, setLoading] = useState(true);

    // 2. Эффект-охранник: если подписки нет — мягко выставляем редирект и не делаем запросов
    useEffect(() => {
        if (user && !hasAiAccess) {
            navigate('/subscription');
        }
    }, [user, hasAiAccess, navigate]);

    useEffect(() => {
        const fetchAiAnalysis = async () => {
            // Если доступа нет, даже не шлем запросы на бэк
            if (!hasAiAccess) return;

            try {
                const res = await fetch(`${API_BASE_URL}/AiForecast/stock-analysis/${currentShopId}`);
                if (res.ok) {
                    const data = await res.json();
                    setAiData(data);
                }
            } catch (err) {
                console.error("Ошибка ИИ-модуля:", err);
            } finally {
                setLoading(false);
            }
        };

        if (currentShopId && hasAiAccess) fetchAiAnalysis();
    }, [currentShopId, hasAiAccess]);

    // Если идет загрузка или у пользователя нет доступа (пока срабатывает редирект)
    if (loading || !hasAiAccess) {
        return (
            <div className="ai-loading-container">
                <div className="ai-loading-icon">🔮</div>
                <h3 className="ai-loading-text">Albiflora AI сканирует состояние бутонов и историю продаж...</h3>
            </div>
        );
    }

    const criticalItems = aiData?.criticalItems || [];
    const procurementSuggestions = aiData?.procurementSuggestions || [];
    const stockHealthIndex = aiData?.stockHealthIndex ?? 100;

    return (
        <div className="ai-page-container">
            <Navbar />
            <div className="ai-content-wrapper">

                {/* Шапка страницы */}
                <div className="ai-header-row">
                    <div>
                        <button onClick={() => navigate(-1)} className="ai-back-btn">
                            ← Назад на склад
                        </button>
                        <h1 className="ai-title">✨ Стратегический ИИ-Ассистент Albiflora</h1>
                    </div>
                    <div className="ai-health-badge">
                        📈 Индекс здоровья склада: {stockHealthIndex}%
                    </div>
                </div>

                {/* Сетка дашборда */}
                <div className="ai-dashboard-grid">

                    {/* КРИТИЧЕСКИЙ СРОК ЖИЗНИ */}
                    <div className="ai-card wilt">
                        <h3 className="title-wilt">🚨 Риск списания партий (Увядание)</h3>
                        {criticalItems.length === 0 ? (
                            <p style={{ color: '#7f8c8d' }}>Увядающих цветов не обнаружено. Отличная работа со складом!</p>
                        ) : (
                            criticalItems.map((item, index) => (
                                <div key={index} className="ai-item-row">
                                    <div className="ai-item-header">
                                        <span>{item.flowerName}</span>
                                        <span style={{ color: '#ff4d4f' }}>
                                            осталось {item.daysToWilt} дн. ({item.stemsLeft} шт)
                                        </span>
                                    </div>
                                    <p className="ai-wilt-advice">
                                        <strong>Рекомендация ИИ (риск {item.wasteProbability}%):</strong> {item.action}
                                    </p>
                                </div>
                            ))
                        )}
                    </div>

                    {/* УМНАЯ ЗАКУПКА */}
                    <div className="ai-card procure">
                        <h3 className="title-procure">📦 Генератор оптимального предзаказа</h3>
                        {procurementSuggestions.length === 0 ? (
                            <p style={{ color: '#7f8c8d' }}>Ассортимент оптимален, закупки не требуются.</p>
                        ) : (
                            procurementSuggestions.map((item, index) => (
                                <div key={index} className="ai-item-row">
                                    <div className="ai-item-header">
                                        <span>{item.flowerName}</span>
                                        <span className="ai-procure-badge">
                                            Рекомендуется: +{item.recommendedQuantity} шт
                                        </span>
                                    </div>
                                    <div className="ai-item-subtext">
                                        Текущий остаток: {item.currentStock} шт | <span className="ai-item-reason">{item.reason}</span>
                                    </div>
                                </div>
                            ))
                        )}
                    </div>

                </div>
            </div>
        </div>
    );
};

export default AiForecastPage;