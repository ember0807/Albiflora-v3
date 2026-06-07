import React, { createContext, useState, useContext } from 'react';

const AuthContext = createContext(null);

export const AuthProvider = ({ children }) => {
    // Инициализация пользователя
    const [user, setUser] = useState(() => {
        const savedUser = localStorage.getItem('user');
        const token = localStorage.getItem('token');
        return savedUser && token ? JSON.parse(savedUser) : null;
    });

    // Добавляем состояние активного магазина
    const [activeShopId, setActiveShopId] = useState(() => {
        return localStorage.getItem('shopId') || '1';
    });

    const login = (userData) => {
        localStorage.setItem('user', JSON.stringify(userData));
        setUser(userData);
    };

    const logout = () => {
        localStorage.clear();
        setUser(null);
        setActiveShopId('1');
    };

    // Добавляем функцию смены магазина
    const changeShop = (id) => {
        setActiveShopId(id.toString());
        localStorage.setItem('shopId', id.toString());
    };

    return (
        // Передаем всё необходимое в value
        <AuthContext.Provider value={{ user, login, logout, activeShopId, changeShop }}>
            {children}
        </AuthContext.Provider>
    );
};

export const useAuth = () => useContext(AuthContext);
