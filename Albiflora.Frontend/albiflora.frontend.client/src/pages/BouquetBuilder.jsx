import React, { useState, useEffect, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { API_BASE_URL } from '../config';
import { useAuth } from '../context/AuthContext';
import '../styles/BouquetBuilder.css';

const BouquetBuilder = () => {
    const navigate = useNavigate();
    const { activeShopId } = useAuth();

    // Состояния
    const [inventory, setInventory] = useState([]);
    const [cart, setCart] = useState([]);
    const [searchTerm, setSearchTerm] = useState('');
    const [name, setName] = useState('');
    const [price, setPrice] = useState('');
    const [photo, setPhoto] = useState(null);

    // Загрузка склада
    useEffect(() => {
        if (!activeShopId) return;
        fetch(`${API_BASE_URL}/Inventory/shop/${activeShopId}`)
            .then(res => res.json())
            .then(data => setInventory(data))
            .catch(err => console.error("Ошибка загрузки склада:", err));
    }, [activeShopId]);

    // Фильтрация склада по поиску
    const filteredInventory = inventory.filter(item =>
        item.flower.name.toLowerCase().includes(searchTerm.toLowerCase())
    );

    // Логика добавления/удаления (с проверкой остатков)
    const updateCart = (item, delta) => {
        setCart(prev => {
            const existing = prev.find(i => i.inventoryItemId === item.id);

            if (delta > 0) { // Добавление
                const currentInCart = existing ? existing.quantity : 0;
                if (currentInCart >= item.quantity) {
                    alert("Недостаточно товара на складе!");
                    return prev;
                }
                if (existing) {
                    return prev.map(i => i.inventoryItemId === item.id ? { ...i, quantity: i.quantity + 1 } : i);
                }
                return [...prev, {
                    inventoryItemId: item.id,
                    name: item.flower.name,
                    purchasePrice: item.purchasePrice,
                    salePrice: item.salePrice,
                    quantity: 1
                }];
            } else { // Удаление
                if (!existing) return prev;
                if (existing.quantity === 1) {
                    return prev.filter(i => i.inventoryItemId !== item.id);
                }
                return prev.map(i => i.inventoryItemId === item.id ? { ...i, quantity: i.quantity - 1 } : i);
            }
        });
    };

    // Экономические расчеты
    const totals = useMemo(() => {
        return cart.reduce((acc, item) => ({
            cost: acc.cost + (item.purchasePrice * item.quantity),
            sale: acc.sale + (item.salePrice * item.quantity)
        }), { cost: 0, sale: 0 });
    }, [cart]);

    // Сохранение букета
    const handleSave = async (e) => {
        e.preventDefault();
        if (!photo) { alert("Выберите фото!"); return; }

        const formData = new FormData();
        formData.append('name', name);
        formData.append('price', price.toString());
        formData.append('shopId', activeShopId.toString());
        // Отправляем JSON-строку под именем, которое ждет контроллер
        formData.append('ingredientsJson', JSON.stringify(cart.map(i => ({
            inventoryItemId: i.inventoryItemId,
            quantity: i.quantity
        }))));
        formData.append('photo', photo);

        const res = await fetch(`${API_BASE_URL}/Bouquets/upload`, {
            method: 'POST',
            body: formData
        });

        if (res.ok) {
            alert('Букет успешно создан!');
            setCart([]); setName(''); setPrice(''); setPhoto(null);
        } else {
            const errorText = await res.text();
            alert(`Ошибка сервера: ${errorText}`);
        }
    };

    return (
        <div className="builder-page">
            <header className="builder-header">
                <h2>💐 Конструктор букета</h2>
                <button className="btn-back" onClick={() => navigate('/florist')}>← Назад к складу</button>
            </header>

            <div className="builder-layout">
                {/* Левая колонка: Склад */}
                <section className="inventory-list">
                    <input
                        className="search-input"
                        placeholder="🔍 Поиск по складу..."
                        value={searchTerm}
                        onChange={(e) => setSearchTerm(e.target.value)}
                    />
                    {filteredInventory.map(item => (
                        <div key={item.id} className="item-card">
                            <span>{item.flower.name} <small>({item.quantity} шт.)</small></span>
                            <div className="controls">
                                <button className="btn-min" onClick={() => updateCart(item, -1)}>-</button>
                                <button className="btn-plus" onClick={() => updateCart(item, 1)}>+</button>
                            </div>
                        </div>
                    ))}
                </section>

                {/* Правая колонка: Корзина */}
                <section className="cart-list sticky-cart">
                    <h3 className="column-header">Состав букета</h3>
                    {cart.length === 0 ? <p className="empty-msg">Корзина пуста</p> : cart.map((item, idx) => (
                        <div key={idx} className="cart-item">
                            <span className="cart-item-name">{item.name}</span>
                            <span className="cart-item-info">{item.quantity} шт.</span>
                        </div>
                    ))}

                    <div className="totals-block">
                        <div className="stats-row">
                            <span className="stats-label">Себестоимость:</span>
                            <span className="stats-value">{totals.cost} ₽</span>
                        </div>
                        <div className="stats-row stats-sale">
                            <span className="stats-label">Цена букета:</span>
                            <span className="stats-value">{totals.sale} ₽</span>
                        </div>
                    </div>

                    <form onSubmit={handleSave} className="builder-form">
                        <input className="form-input" placeholder="Название букета" required onChange={e => setName(e.target.value)} value={name} />
                        <input className="form-input" type="number" placeholder="Финальная цена" required onChange={e => setPrice(e.target.value)} value={price} />
                        <label className={`custom-file-upload ${photo ? 'file-selected' : ''}`}>
                            <input
                                type="file"
                                className="hidden-file-input"
                                onChange={e => setPhoto(e.target.files[0])}
                                required
                            />
                            {photo ? `📁 ${photo.name}` : "📸 Выбрать фото букета"}
                        </label>
                        <button
                            type="submit"
                            className="btn-submit-bouquet"
                            disabled={cart.length === 0}
                        >
                            {cart.length === 0 ? "Добавьте товары" : "Создать букет"}
                        </button>
                    </form>
                </section>
            </div>
        </div>
    );
};

export default BouquetBuilder;