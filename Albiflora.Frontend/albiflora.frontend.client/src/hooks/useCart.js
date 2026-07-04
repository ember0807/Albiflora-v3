import { useState, useMemo } from 'react';

export const useCart = () => {
    const [cart, setCart] = useState([]);

    const updateCart = (item, delta, maxAvailable) => {
        setCart(prev => {
            const existing = prev.find(i => i.inventoryItemId === item.id);
            const currentInCart = existing ? existing.quantity : 0;

            if (delta > 0 && currentInCart >= maxAvailable) {
                alert("Недостаточно товара на складе!");
                return prev;
            }

            if (delta > 0) {
                return existing
                    ? prev.map(i => i.inventoryItemId === item.id ? { ...i, quantity: i.quantity + 1 } : i)
                    : [...prev, { inventoryItemId: item.id, name: item.flower.name, purchasePrice: item.purchasePrice, salePrice: item.salePrice, quantity: 1 }];
            }

            return existing && existing.quantity > 1
                ? prev.map(i => i.inventoryItemId === item.id ? { ...i, quantity: i.quantity - 1 } : i)
                : prev.filter(i => i.inventoryItemId !== item.id);
        });
    };

    const totals = useMemo(() => cart.reduce((acc, item) => ({
        cost: acc.cost + (item.purchasePrice * item.quantity),
        sale: acc.sale + (item.salePrice * item.quantity)
    }), { cost: 0, sale: 0 }), [cart]);

    return { cart, setCart, updateCart, totals };
};