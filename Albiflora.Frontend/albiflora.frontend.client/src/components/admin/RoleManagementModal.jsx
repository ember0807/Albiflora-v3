import React from 'react';

const RoleManagementModal = ({
    isOpen,
    onClose,
    onSave,
    selectedUser,
    selectedRole,
    setSelectedRole,
    selectedShopId,
    setSelectedShopId,
    shops
}) => {
    if (!isOpen || !selectedUser) return null;

    return (
        <div className="modal-overlay">
            <div className="modal-content">
                <h3>Настройка прав доступа</h3>
                <form onSubmit={onSave} className="admin-form">
                    <p style={{ marginBottom: '15px' }}>
                        Редактирование пользователя: <br />
                        <strong>{selectedUser.email}</strong> (ID: {selectedUser.id})
                    </p>

                    <div className="form-group">
                        <label>Роль в системе</label>
                        <select
                            value={selectedRole}
                            onChange={e => setSelectedRole(e.target.value)}
                            className="form-input"
                        >
                            <option value="User">User (Клиент)</option>
                            <option value="Florist">Florist (Флорист)</option>
                            <option value="Admin">Admin (Директор)</option>
                        </select>
                    </div>

                    <div className="form-group">
                        <label>Привязать к магазину</label>
                        <select
                            value={selectedShopId}
                            onChange={e => setSelectedShopId(e.target.value)}
                            className="form-input"
                        >
                            <option value="">Без магазина (Резерв)</option>
                            {shops.map(s => (
                                <option key={s.id} value={s.id}>
                                    {s.name}
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="modal-actions" style={{ marginTop: '20px' }}>
                        <button type="button" className="btn-cancel" onClick={onClose}>
                            Отмена
                        </button>
                        <button type="submit" className="btn-save-rights">
                            Сохранить изменения
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default RoleManagementModal;