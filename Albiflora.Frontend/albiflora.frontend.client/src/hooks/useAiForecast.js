import { useState, useEffect, useCallback } from 'react';
import { API_BASE_URL } from '../config';

export const useAiForecast = (shopId, hasAccess) => {
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    const fetchData = useCallback(async () => {
        if (!hasAccess || !shopId) return;

        setLoading(true);
        try {
            const res = await fetch(`${API_BASE_URL}/AiForecast/stock-analysis/${shopId}`);
            if (!res.ok) throw new Error('Ошибка сервера');
            const json = await res.json();
            setData(json);
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    }, [shopId, hasAccess]);

    useEffect(() => {
        fetchData();
    }, [fetchData]);

    return { data, loading, error, refetch: fetchData };
};