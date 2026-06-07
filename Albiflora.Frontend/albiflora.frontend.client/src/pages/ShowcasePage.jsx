import React, { useEffect, useState } from 'react';
import Swal from 'sweetalert2';
import { API_BASE_URL } from '../config';
import { useAuth } from '../context/AuthContext';
import Navbar from '../components/Navbar';
import '../styles/Showcase.css';

const ShowcasePage = () => {
    const [bouquets, setBouquets] = useState([]);
    const { user } = useAuth();
    const isAdminOrFlorist = user?.role === 'admin' || user?.role === 'florist';

    useEffect(() => {
        fetch(`${API_BASE_URL}/Bouquets`)
            .then(res => res.json())
            .then(data => setBouquets(data))
            .catch(err => console.error("Ошибка загрузки:", err));
    }, []);

    // Логика удаления (с красивым окном)
    const handleDelete = async (id) => {
        const result = await Swal.fire({
            title: 'Удалить букет?',
            text: "Это действие нельзя отменить",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#d33',
            cancelButtonColor: '#3085d6',
            confirmButtonText: 'Да, удалить'
        });

        if (result.isConfirmed) {
            const res = await fetch(`${API_BASE_URL}/Bouquets/${id}`, { method: 'DELETE' });
            if (res.ok) {
                setBouquets(bouquets.filter(b => b.id !== id));
                Swal.fire('Удалено!', '', 'success');
            }
        }
    };

    // Логика добавления в корзину
    const addToCart = (bouquet) => {
        const cart = JSON.parse(localStorage.getItem('cart') || '[]');
        cart.push(bouquet);
        localStorage.setItem('cart', JSON.stringify(cart));

        // Красивое уведомление о добавлении
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: 'success',
            title: `${bouquet.name} в корзине!`,
            showConfirmButton: false,
            timer: 1500
        });
    };

    return (
        <div className="showcase-page">
            <Navbar />
            <div className="showcase-container">
                <h1 className="showcase-title">🌸 Онлайн-витрина</h1>
                <div className="bouquet-grid">
                    {bouquets.map(b => (
                        <div key={b.id} className="bouquet-card">
                            <img src={`${API_BASE_URL.replace('/api', '')}${b.photoUrl}`} alt={b.name} className="bouquet-img" />
                            <h3>{b.name}</h3>
                            <p>{b.price} ₽</p>

                            {isAdminOrFlorist ? (
                                <button className="btn-delete" onClick={() => handleDelete(b.id)}>Удалить</button>
                            ) : (
                                <button className="btn-order" onClick={() => addToCart(b)}>В корзину</button>
                            )}
                        </div>
                    ))}
                </div>
            </div>
            <footer className="shop-footer">
                <p>Albiflora © 2026 | Контакты: +7 (999) 000-00-00</p>
                <p>ул. Цветочная, 1 | Работаем: 09:00 - 21:00</p>
            </footer>
        </div>
    );
};

export default ShowcasePage;