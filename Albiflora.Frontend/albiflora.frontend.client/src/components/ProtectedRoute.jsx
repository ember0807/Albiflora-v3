import React from 'react';
import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const ProtectedRoute = ({ children, allowedRoles }) => {
    const { user } = useAuth();

    if (!user) return <Navigate to="/login" replace />;

    // 1. Приводим роль пользователя к нижнему регистру (используем ?. на случай, если роли нет)
    const userRole = user.role?.toLowerCase();

    // 2. Приводим весь массив разрешенных ролей к нижнему регистру
    const normalizedAllowedRoles = allowedRoles?.map(role => role.toLowerCase());

    // 3. Сравниваем
    if (allowedRoles && !normalizedAllowedRoles.includes(userRole)) {
        console.warn(`Доступ запрещен для роли: ${user.role}. Ожидались: ${allowedRoles.join(', ')}`);
        return <Navigate to="/showcase" replace />;
    }

    return children;
};


export default ProtectedRoute;
