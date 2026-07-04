import React from 'react';

const StaffTable = ({ users, onEditRole, onUserClick }) => {
    return (
        <div className="staff-table-container">
            <h3>👥 Список сотрудников</h3>
            <table className="admin-table">
                <thead>
                    <tr>
                        <th>Имя</th>
                        <th>Email</th>
                        <th>Роль</th>
                        <th>Действия</th>
                    </tr>
                </thead>
                <tbody>
                    {users.map(user => (
                        <tr key={user.id} onClick={() => onUserClick(user)}>
                            <td>{user.name}</td>
                            <td>{user.email}</td>
                            <td><span className={`badge-role ${user.role}`}>{user.role}</span></td>
                            <td>
                                <button
                                    className="btn-edit"
                                    onClick={(e) => { e.stopPropagation(); onEditRole(user); }}
                                >
                                    Изменить роль
                                </button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default StaffTable;