import { fileURLToPath, URL } from 'node:url';
import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';

export default defineConfig({
    plugins: [plugin()],
    resolve: {
        alias: {
            '@': fileURLToPath(new URL('./src', import.meta.url))
        },
        dedupe: ['react', 'react-dom']
    },
    build: {
        outDir: 'dist'
    },
    // ДОБАВЛЯЕМ ЭТОТ БЛОК ДЛЯ СВЯЗИ С ДОКЕРОМ:
    server: {
        host: true,      // Разрешает Vite слушать внешние запросы (внутри контейнера)
        port: 3000,      // Заставим Vite крутиться на порту 3000
        watch: {
            usePolling: true // Включает принудительный опрос файлов (критично для Docker!)
        }
    }
});