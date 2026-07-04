import { useState } from 'react';
import { API_BASE_URL } from '../config';

export const useAdminActions = () => {
    const [loading, setLoading] = useState(false);

    // Универсальный запрос, чтобы не писать каждый раз одно и то же
    const apiRequest = async (url, options = {}) => {
        setLoading(true);
        try {
            const response = await fetch(`${API_BASE_URL}${url}`, {
                ...options,
                credentials: 'include', // Важно для передачи кук/токенов
                headers: {
                    'Content-Type': 'application/json',
                    ...options.headers,
                },
            });

            if (!response.ok) {
                const errorData = await response.text();
                throw new Error(errorData || 'Произошла ошибка при запросе к API');
            }

            return await response.json();
        } catch (err) {
            console.error("API Error:", err.message);
            throw err; // Пробрасываем, чтобы компонент мог обработать ошибку (например, показать alert)
        } finally {
            setLoading(false);
        }
    };

    const fetchDashboardData = async () => {
        // Загружаем пользователей и магазины параллельно
        const [users, shops] = await Promise.all([
            apiRequest('/Admin/users'),
            apiRequest('/Shops')
        ]);
        return { users, shops };
    };

    const assignRole = async (userId, role, shopId) => {
        return await apiRequest('/Admin/assign-role', {
            method: 'POST',
            body: JSON.stringify({ userId, role, shopId: shopId ? parseInt(shopId) : null })
        });
    };

    const createShop = async (shopData) => {
        return await apiRequest('/Admin/shops', {
            method: 'POST',
            body: JSON.stringify(shopData)
        });
    };

    const relocateShop = async (shopId, relocateData) => {
        return await apiRequest(`/Admin/shops/${shopId}/relocate`, {
            method: 'PUT',
            body: JSON.stringify(relocateData)
        });
    };

    const closeShop = async (shopId) => {
        return await apiRequest(`/Admin/shops/${shopId}/close`, { method: 'DELETE' });
    };

    return {
        loading,
        fetchDashboardData,
        assignRole,
        createShop,
        relocateShop,
        closeShop
    };
};