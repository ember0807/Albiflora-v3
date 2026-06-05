# Этап сборки фронтенда
FROM node:20-alpine AS build
WORKDIR /app

COPY package*.json ./
# Добавляем флаг, который разрешит поставить Яндекс.Карты поверх React 19
RUN npm install --legacy-peer-deps

COPY . .
RUN npm run build

# Этап запуска на Nginx
FROM nginx:stable-alpine AS final
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]