# Etapa 1: compilación de Vite + TypeScript con pnpm
FROM node:22-alpine AS build
WORKDIR /app

RUN corepack enable && corepack prepare pnpm@10.33.4 --activate

COPY package.json pnpm-lock.yaml ./
RUN pnpm install --frozen-lockfile

COPY . .

ARG VITE_API_URL=/api
ARG VITE_MICROSOFT_CLIENT_ID
ARG VITE_MICROSOFT_REDIRECT_URI=http://localhost:5173/auth/microsoft/callback
ARG VITE_MICROSOFT_TENANT=common

RUN pnpm build

# Etapa 2: servidor estático + proxy /api hacia el contenedor de la API
FROM nginx:1.27-alpine AS final

COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html

EXPOSE 80
