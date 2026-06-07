import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import '../styles/CartPage.css';

const CartPage = () => {
    const navigate = useNavigate();
    const [cart, setCart] = useState(JSON.parse(localStorage.getItem('cart') || '[]'));

    // Состояние доп. услуг
    const [services, setServices] = useState({
        delivery: false,
        card: false,
        ribbon: false
    });

    const remove = (idx) => {
        const newCart = cart.filter((_, i) => i !== idx);
        setCart(newCart);
        localStorage.setItem('cart', JSON.stringify(newCart));
    };

    if (cart.length === 0) {
        return (
            <div className="empty-cart">
                <h2>Ваша корзина пуста 🌸</h2>
                <p>Похоже, вы еще ничего не выбрали.</p>
                <button className="btn-primary" onClick={() => navigate('/showcase')}>
                    Вернуться к покупкам
                </button>
            </div>
        );
    }

    return (
        <div className="cart-page">
            <h2>🛒 Мой заказ</h2>
            <div className="cart-items">
                {cart.map((item, idx) => (
                    <div key={idx} className="cart-row">
                        <span>{item.name} — <b>{item.price} ₽</b></span>
                        <button onClick={() => remove(idx)} style={{ color: 'red' }}>Удалить</button>
                        
                    </div>

                ))}
            </div>

            <div className="add-services">
                <h3>Дополнительные услуги:</h3>
                <div className="service-item">
                    <input type="checkbox" onChange={() => setServices({ ...services, delivery: !services.delivery })} />
                    <label>Курьерская доставка (+300 ₽)</label>
                </div>
                <div className="service-item">
                    <input type="checkbox" onChange={() => setServices({ ...services, card: !services.card })} />
                    <label>Подписать открытку (+50 ₽)</label>
                </div>
                <div className="service-item">
                    <input type="checkbox" onChange={() => setServices({ ...services, ribbon: !services.ribbon })} />
                    <label>Премиум лента (+100 ₽)</label>
                </div>
            </div>

            <div style={{ marginTop: '20px' }}>
                <button className="btn-primary" onClick={() => alert('Оформляем заказ!')}>
                    Оформить заказ
                </button>
                <button className="btn-primary" onClick={() => navigate('/showcase')}>
                    Вернуться к покупкам
                </button>
            </div>
        </div>
    );
};

export default CartPage;