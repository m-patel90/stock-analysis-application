# Build stage
FROM node:20-alpine AS build
WORKDIR /app
COPY package.json package-lock.json* ./
RUN npm ci
COPY . .
RUN npm run build

# Serve via nginx
FROM nginx:alpine
COPY --from=build /app/dist/stock-app /usr/share/nginx/html
EXPOSE 8080
