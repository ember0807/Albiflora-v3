import React, { useEffect, useState, useCallback, startTransition, useMemo } from 'react';
import '../styles/Dashboard.css';
import '../styles/FloristPage.css';
import { useNavigate } from 'react-router-dom';
import { API_BASE_URL } from '../config';
import { useAuth } from '../context/AuthContext';

const FloristPage = () => {
    const navigate = useNavigate();
    const { user, activeShopId, changeShop } = useAuth();
    // Определяем текущий магазин из контекста, localStorage или по умолчанию '1'
    const shopId = parseInt(activeShopId || localStorage.getItem('shopId') || '1');

    // Состояния для данных склада и модальных окон
    const [inventory, setInventory] = useState([]);
    const [shopData, setShopData] = useState({ tariffPlan: 0, isActive: false });
    const [isAddModalOpen, setIsAddModalOpen] = useState(false);
    const [isBouquetModalOpen, setIsBouquetModalOpen] = useState(false);
    const [newFlower, setNewFlower] = useState({ name: '', variety: '', quantity: 0, price: 0, salePrice: 0 });
    const [shops, setShops] = useState([]);
    const [deliveryShopId, setDeliveryShopId] = useState('');
    const [bouquetName, setBouquetName] = useState('');
    const [bouquetPrice, setBouquetPrice] = useState('');
    const [bouquetPhoto, setBouquetPhoto] = useState(null);
    const [sortConfig, setSortConfig] = useState({ key: null, direction: null });

    // Единый конфиг для модалок (продажа/списание/сообщения)
    const [modalConfig, setModalConfig] = useState({
        isOpen: false, type: 'message', title: '', message: '', productId: null, actionType: '', inputValue: ''
    });

    // Функция загрузки данных склада и информации о магазине (используем useCallback для оптимизации)
    const loadData = useCallback(async () => {
        if (!shopId) return;
        try {
            // Получаем инфо о магазине
            const shopRes = await fetch(`${API_BASE_URL}/Shops/${shopId}`);
            if (shopRes.ok) {
                const sData = await shopRes.json();
                startTransition(() => {
                    setShopData({ tariffPlan: sData.tariffPlan, isActive: sData.isSubscriptionActive, name: sData.name, address: sData.address });
                });
            }
            // Получаем текущие остатки на складе
            const invRes = await fetch(`${API_BASE_URL}/Inventory/shop/${shopId}`);
            if (invRes.ok) {
                const invData = await invRes.json();
                startTransition(() => { setInventory(invData); });
            }
        } catch (err) { console.error("Ошибка синхронизации склада:", err); }
    }, [shopId]);

    const [existingFlowers, setExistingFlowers] = useState([]);

    // Загружаем каталог существующих цветов только при открытии модалки добавления
    useEffect(() => {
        if (isAddModalOpen) {
            fetch(`${API_BASE_URL}/Flowers`)
                .then(res => res.json())
                .then(data => setExistingFlowers(data))
                .catch(err => console.error("Ошибка загрузки каталога:", err));
        }
    }, [isAddModalOpen]);

    // Инициализация загрузки при монтировании
    useEffect(() => { loadData(); }, [loadData]);

    // Оптимизация списков для выпадающих списков (datalist)
    const uniqueNames = useMemo(() => [...new Set(existingFlowers.map(f => f.name))], [existingFlowers]);
    const varietiesForSelectedName = useMemo(() => {
        return [...new Set(existingFlowers.filter(f => f.name === newFlower.name).map(f => f.variety))];
    }, [existingFlowers, newFlower.name]);

    // Админ может видеть список всех магазинов для переключения
    useEffect(() => {
        if (user?.role?.toLowerCase() === 'admin' && shops.length === 0) {
            fetch(`${API_BASE_URL}/Shops`)
                .then(res => { if (!res.ok) throw new Error(); return res.json(); })
                .then(data => { setShops(data); if (!localStorage.getItem('shopId') && data.length > 0) changeShop(data[0].id); })
                .catch(err => console.error("Ошибка загрузки точек сети:", err));
        }
    }, [user, shops.length, changeShop]);

    // Автоматическая установка текущего магазина для операций доставки
    useEffect(() => {
        if (user?.role === 'Admin') {
            let targetShopId = shops.length === 1 ? shops[0].id : (shops.find(s => s.id === shopId)?.id || shops[0]?.id);
            if (targetShopId !== undefined && deliveryShopId !== targetShopId) {
                const timer = setTimeout(() => setDeliveryShopId(targetShopId), 0);
                return () => clearTimeout(timer);
            }
        }
    }, [user, shops, shopId, deliveryShopId]);

    // Обработчик отправки формы новой поставки
    const handleAddInventory = async (e) => {
        e.preventDefault();

        // ВАЖНО: Если роль не admin, берем текущий shopId из контекста
        const targetShopId = (user?.role?.toLowerCase() === 'admin') ? deliveryShopId : shopId;

        if (!targetShopId) return; // Если все еще пусто, ничего не делаем

        const foundFlower = existingFlowers.find(f => f.name.toLowerCase() === newFlower.name.toLowerCase() && f.variety.toLowerCase() === newFlower.variety.toLowerCase());

        // Используем targetShopId вместо deliveryShopId
        const payload = {
            shopId: parseInt(targetShopId),
            flowerName: newFlower.name,
            variety: newFlower.variety,
            quantity: newFlower.quantity,
            purchasePrice: newFlower.price,
            salePrice: newFlower.salePrice,
            flowerId: foundFlower ? foundFlower.id : null
        };

        try {
            const response = await fetch(`${API_BASE_URL}/Inventory`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            if (response.ok) {
                setModalConfig({ isOpen: true, type: 'message', title: 'Успех', message: 'Поставка добавлена!' });
                setIsAddModalOpen(false);
                setNewFlower({ name: '', variety: '', quantity: 0, price: 0, salePrice: 0 });
                loadData();
            } else setModalConfig({ isOpen: true, type: 'message', title: 'Ошибка', message: 'Не удалось добавить поставку.' });
        } catch (err) { setModalConfig({ isOpen: true, type: 'message', title: 'Ошибка', message: 'Ошибка сети.' }); }
    };

    // Открытие модалки для действий (продажа/списание)
    const _handleAction = (id, type) => {
        setModalConfig({ isOpen: true, type: 'prompt', title: type === 'sale' ? 'Продажа' : 'Списание', message: `Введите количество:`, productId: id, actionType: type, inputValue: '1' });
    };

    // Отправка данных букета на сервер
    const handleCreateBouquet = async (e) => {
        e.preventDefault();
        const formData = new FormData();
        formData.append('name', bouquetName); formData.append('price', bouquetPrice); formData.append('photo', bouquetPhoto); formData.append('shopId', shopId);
        try {
            const response = await fetch(`${API_BASE_URL}/Bouquets/upload`, { method: 'POST', body: formData });
            if (response.ok) { alert("Букет на витрине!"); setIsBouquetModalOpen(false); setBouquetName(''); setBouquetPrice(''); setBouquetPhoto(null); }
        } catch (error) { console.error(error); }
    };

    // Проверка доступа к ИИ-функциям (активная подписка + тариф)
    const hasAiAccess = shopData.isActive && shopData.tariffPlan >= 1;

    // Сортировка таблицы на стороне клиента
    const sortedInventory = useMemo(() => {
        let sortableItems = [...inventory];
        if (sortConfig.key !== null) {
            sortableItems.sort((a, b) => {
                const getValue = (item, key) => (key === 'name' ? item.flower?.name || '' : key === 'variety' ? item.flower?.variety || '' : item[key]);
                const valA = getValue(a, sortConfig.key); const valB = getValue(b, sortConfig.key);
                return valA < valB ? (sortConfig.direction === 'asc' ? -1 : 1) : valA > valB ? (sortConfig.direction === 'asc' ? 1 : -1) : 0;
            });
        }
        return sortableItems;
    }, [inventory, sortConfig]);

    // Переключение направления сортировки
    const requestSort = (key) => {
        let direction = 'asc';
        if (sortConfig.key === key && sortConfig.direction === 'asc') direction = 'desc';
        else if (sortConfig.key === key && sortConfig.direction === 'desc') { direction = null; key = null; }
        setSortConfig({ key, direction });
    };
    return (
        <div className="dashboard-container">
            {/* Сайдбар с навигацией по разделам */}
            <aside className="sidebar">
                <div className="sidebar-logo">🌸 Albiflora</div>
                <nav className="sidebar-nav">
                    <button className="active">📦 Склад и Остатки</button>
                    <button className="btn-primary" onClick={() => navigate('/bouquet-builder')}>
                        Конструктор букетов
                    </button>
                    <button className="nav-btn">📊 Отчеты по выручке</button>
                    {/* Кнопка ИИ: доступна только если оплачен тариф */}
                    <button className={!hasAiAccess ? "nav-ai locked" : "nav-ai"} onClick={() => navigate(hasAiAccess ? '/ai-forecast' : '/subscription')}>
                        ✨ ИИ Прогноз {!hasAiAccess && "🔒"}
                    </button>
                </nav>
            </aside>

            <main className="dashboard-main">
                {/* Заголовок с переключателем магазинов для админа */}
                <header className="dashboard-header">
                    <div className="header-info-container">
                        <div>
                            <h2>Оперативное управление</h2>
                            {user?.role?.toLowerCase() === 'admin' && shops.length > 0 ? (
                                <div className="shop-dashboard-switcher">
                                    <select className="styled-select" value={shopId} onChange={(e) => changeShop(parseInt(e.target.value))}>
                                        {shops.map(s => <option key={s.id} value={s.id}>🏪 {s.name} (📍 {s.address.split(',').slice(-1)[0].trim()})</option>)}
                                    </select>
                                </div>
                            ) : (
                                <div className="static-shop-info">
                                    <div className="static-shop-name">🏪 {shopData.name}</div>
                                    <div className="static-shop-address">📍 {shopData.address}</div>
                                </div>
                            )}
                        </div>
                    </div>
                    <div className="header-controls">
                        <button className="btn-secondary" onClick={() => navigate('/showcase')}>📸 Витрина</button>
                        <button className="btn-primary" onClick={() => setIsAddModalOpen(true)}>+ Поставка</button>
                    </div>
                </header>

                {/* Модальное окно: Добавление новой поставки */}
                {isAddModalOpen && (
                    <div className="modal-overlay">
                        <div className="modal-content">
                            <h3>📦 Новая поставка</h3>
                            <form onSubmit={handleAddInventory} className="bouquet-form">
                                {/* Выбор магазина для поставки (доступно только админу) */}
                                {user?.role?.toLowerCase() === 'admin' && (
                                    <select className="form-input styled-select" value={deliveryShopId} onChange={e => setDeliveryShopId(e.target.value)} required>
                                        <option value="" disabled>-- Выберите точку --</option>
                                        {shops.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
                                    </select>
                                )}
                                {/* Инпуты с автозаполнением из datalist */}
                                <input list="names-list" className="form-input" placeholder="Название (Роза...)" value={newFlower.name} onChange={e => setNewFlower({ ...newFlower, name: e.target.value, variety: '' })} required />
                                <datalist id="names-list">{uniqueNames.map((n, i) => <option key={i} value={n} />)}</datalist>
                                <input list="varieties-list" className="form-input" placeholder="Сорт" value={newFlower.variety} onChange={e => setNewFlower({ ...newFlower, variety: e.target.value })} disabled={!newFlower.name} required />
                                <datalist id="varieties-list">{varietiesForSelectedName.map((v, i) => <option key={i} value={v} />)}</datalist>
                                <input type="number" className="form-input" placeholder="Количество" value={newFlower.quantity === 0 ? '' : newFlower.quantity} onChange={e => setNewFlower({ ...newFlower, quantity: parseInt(e.target.value) || 0 })} required />
                                <div className="form-row">
                                    <input type="number" className="form-input" placeholder="Цена закупки" value={newFlower.price === 0 ? '' : newFlower.price} onChange={e => setNewFlower({ ...newFlower, price: parseFloat(e.target.value) || 0 })} required />
                                    <input type="number" className="form-input" placeholder="Цена продажи" value={newFlower.salePrice === 0 ? '' : newFlower.salePrice} onChange={e => setNewFlower({ ...newFlower, salePrice: parseFloat(e.target.value) || 0 })} required />
                                </div>
                                <div className="modal-actions">
                                    <button type="button" className="btn-cancel" onClick={() => setIsAddModalOpen(false)}>Отмена</button>
                                    <button type="submit" className="btn-save-bouquet">Принять</button>
                                </div>
                            </form>
                        </div>
                    </div>
                )}

                {/* Модальное окно: Дизайнер букета */}
                {isBouquetModalOpen && (
                    <div className="modal-overlay">
                        <div className="modal-content bouquet-modal">
                            <h3>🎨 Дизайнер букета</h3>
                            <form onSubmit={handleCreateBouquet} className="bouquet-form">
                                <input type="text" placeholder="Название букета" className="form-input" value={bouquetName} onChange={(e) => setBouquetName(e.target.value)} required />
                                <input type="number" placeholder="Цена продажи" className="form-input" value={bouquetPrice} onChange={(e) => setBouquetPrice(e.target.value)} required />
                                <input type="file" onChange={(e) => setBouquetPhoto(e.target.files[0])} accept="image/*" className="form-input" />
                                <div className="modal-actions">
                                    <button type="button" className="btn-cancel" onClick={() => setIsBouquetModalOpen(false)}>Отмена</button>
                                    <button type="submit" className="btn-save-bouquet">Выставить</button>
                                </div>
                            </form>
                        </div>
                    </div>
                )}

                {/* Основная таблица инвентаря */}
                <section className="inventory-section">
                    <div className="table-card">
                        <table className="inventory-table">
                            <thead>
                                <tr>
                                    {['id', 'name', 'variety', 'quantity', 'purchasePrice', 'salePrice'].map((col) => (
                                        <th key={col} className="sortable-th" onClick={() => requestSort(col)}>
                                            {/* Заголовки таблицы с логикой сортировки */}
                                            {col === 'id' ? 'ID' : col === 'name' ? 'Название' : col === 'variety' ? 'Сорт' : col === 'quantity' ? 'Остаток' : col === 'purchasePrice' ? 'Закупка' : 'Цена'}
                                            {sortConfig.key === col && (sortConfig.direction === 'asc' ? ' ▲' : ' ▼')}
                                        </th>
                                    ))}
                                    {hasAiAccess && <th className="ai-header-th">✨ ИИ-Аналитика</th>}
                                    <th>Действия</th>
                                </tr>
                            </thead>
                            <tbody>
                                {sortedInventory.map((item) => {
                                    // Расчет дней до увядания для индикации
                                    const daysToWilt = item.expiryDate ? Math.max(0, Math.ceil((new Date(item.expiryDate) - new Date()) / (1000 * 60 * 60 * 24))) : 0;
                                    return (
                                        <tr key={item.id}>
                                            <td>{item.id}</td>
                                            <td>{item.flower?.name}</td>
                                            <td>{item.flower?.variety || '—'}</td>
                                            <td>{item.quantity} шт</td>
                                            <td>{item.purchasePrice} ₽</td>
                                            <td>{item.salePrice} ₽</td>
                                            {/* Блок ИИ-аналитики в зависимости от прогноза */}
                                            {hasAiAccess && (
                                                <td>
                                                    <div className="ai-cell-data">
                                                        {item.wasteProbability > 0.4 ? (
                                                            <div className="ai-badge danger" title={`Срок до: ${new Date(item.expiryDate).toLocaleDateString()}`}>
                                                                ⚠ Риск увядания: {Math.round(item.wasteProbability * 100)}%
                                                            </div>
                                                        ) : daysToWilt <= 3 ? (
                                                            <div className="ai-badge warning">⏳ Стойкость: {daysToWilt} дн.</div>
                                                        ) : (
                                                            <div className="ai-badge success">🌿 Свежая партия</div>
                                                        )}
                                                        {item.recommendedDiscount > 0 && <div className="ai-discount-hint">Скидка: <span className="discount-pct">-%{item.recommendedDiscount}</span></div>}
                                                    </div>
                                                </td>
                                            )}
                                            <td className="action-cell">
                                                <button className="btn-action-custom btn-sale" onClick={() => _handleAction(item.id, 'sale')} title="Продать">💰</button>
                                                <button className="btn-action-custom btn-write-off" onClick={() => _handleAction(item.id, 'write-off')} title="Списать">🗑️</button>
                                            </td>
                                        </tr>
                                    );
                                })}
                            </tbody>
                        </table>
                    </div>
                </section>
            </main>

            {/* Модальное окно для ввода количества (продажа или списание) */}
            {modalConfig.isOpen && (
                <div className="modal-overlay">
                    <div className="modal-content modal-container">
                        <h3>{modalConfig.title}</h3>
                        <p className="modal-message">{modalConfig.message}</p>
                        {modalConfig.type === 'prompt' && (
                            <input type="number" className="form-input" value={modalConfig.inputValue} onChange={(e) => setModalConfig({ ...modalConfig, inputValue: e.target.value })} autoFocus />
                        )}
                        <div className="modal-actions modal-actions-container">
                            <button className="btn-cancel" onClick={() => setModalConfig({ ...modalConfig, isOpen: false })}>Закрыть</button>
                            {modalConfig.type === 'prompt' && (
                                <button className="btn-save-bouquet" onClick={async () => {
                                    const qty = parseInt(modalConfig.inputValue);
                                    if (!qty || qty <= 0) return;
                                    // Отправка операции продажи или списания на бэкенд
                                    await fetch(`${API_BASE_URL}/Inventory/${modalConfig.actionType}/${modalConfig.productId}`, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(qty) });
                                    loadData();
                                    setModalConfig({ ...modalConfig, isOpen: false });
                                }}>Выполнить</button>
                            )}
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default FloristPage;