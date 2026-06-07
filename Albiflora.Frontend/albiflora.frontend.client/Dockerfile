# Базовый этап: ставим зависимости и копируем исходники
FROM node:20-alpine AS base
WORKDIR /app
COPY package*.json ./
RUN npm install --legacy-peer-deps
COPY . .

# --- ЭТАП РАЗРАБОТКИ (ДЛЯ ЖИВОГО ОБНОВЛЕНИЯ) ---
FROM base AS development
EXPOSE 3000
CMD ["npm", "run", "dev"]

# --- ЭТАП СБОРКИ ПРОДАКШЕНА (ТО ЧТО БЫЛО РАНЬШЕ) ---
FROM base AS build
RUN npm run build

# Этап запуска готового билда на Nginx
FROM nginx:stable-alpine AS final
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]