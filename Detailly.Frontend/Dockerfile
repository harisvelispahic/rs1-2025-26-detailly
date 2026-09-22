# Detailly web — build context is Detailly.Frontend/ (see docker-compose.yml)

# ---- Build: compile the Angular app into static files ----
FROM node:24.21.0-alpine3.24 AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN npx ng build --configuration production

# ---- Runtime: nginx serves the static files ----
FROM nginx:1.30.5-alpine3.24

COPY docker/nginx.conf /etc/nginx/conf.d/default.conf
COPY docker/env.js.template /etc/detailly/env.js.template
# Scripts in /docker-entrypoint.d/ run on every container start, before nginx
COPY docker/40-generate-env-js.sh /docker-entrypoint.d/40-generate-env-js.sh
RUN chmod +x /docker-entrypoint.d/40-generate-env-js.sh

COPY --from=build /app/dist/rs1-frontend-2025-26/browser /usr/share/nginx/html

EXPOSE 80
