import React, { useState } from 'react';
import { YMaps, Map, Placemark, SearchControl } from '@pbe/react-yandex-maps';

const YANDEX_MAPS_API_KEY = '5c06d69a-dc4b-4ddb-94d9-f7f4b747bc9f';

// Явно перечислим все пропсы, чтобы не запутаться
const ShopCreationModal = ({
    isOpen, onClose, onSave, newShop, setNewShop,
    mapCenter, setMapCenter, handleMapClick, handleAddressSelect
}) => {
    if (!isOpen) return null;

    return (
        <YMaps query={{ apikey: YANDEX_MAPS_API_KEY, lang: 'ru_RU' }}>
            <div className="modal-overlay">
                <div className="modal-content expanded-modal">
                    <h3>🏪 Параметры интеграции новой торговой точки</h3>
                    <form onSubmit={onSave} className="bouquet-form">
                        <div className="form-group">
                            <label>Название филиала</label>
                            <input type="text" className="form-input" value={newShop.name}
                                onChange={e => setNewShop({ ...newShop, name: e.target.value })} required />
                        </div>

                        {/* Карта */}
                        <div className="map-wrapper" style={{ height: '250px', marginBottom: '15px' }}>
                            <Map
                                state={{ center: mapCenter, zoom: 14 }}
                                width="100%"
                                height="100%"
                                onClick={(e) => handleMapClick(e, 'create')}
                            >
                                <SearchControl
                                    options={{ noPlacemark: true, placeholder: 'Введите адрес...' }}
                                    onResultSelect={handleAddressSelect}
                                />
                                <Placemark geometry={mapCenter} />
                            </Map>
                        </div>

                        <div className="form-group checkbox-group">
                            <label className="switch-label">
                                <input type="checkbox" checked={newShop.isOwned}
                                    onChange={e => setNewShop({ ...newShop, isOwned: e.target.checked })} />
                                Помещение в собственности
                            </label>
                        </div>

                        {!newShop.isOwned && (
                            <div className="animate-fade-in">
                                <div className="form-group"><label>Аренда (₽)</label><input type="number" className="form-input" value={newShop.rentPrice} onChange={e => setNewShop({ ...newShop, rentPrice: e.target.value })} /></div>
                                <div className="form-group"><label>Число оплаты</label><input type="number" className="form-input" value={newShop.rentPaymentDate} onChange={e => setNewShop({ ...newShop, rentPaymentDate: e.target.value })} /></div>
                            </div>
                        )}

                        <div className="modal-actions">
                            <button type="button" className="btn-cancel" onClick={onClose}>Отмена</button>
                            <button type="submit" className="btn-save-bouquet">Запустить точку</button>
                        </div>
                    </form>
                </div>
            </div>
        </YMaps>
    );
};

export default ShopCreationModal;