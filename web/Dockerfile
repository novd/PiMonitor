# --- build ---
FROM node:20-alpine AS build
WORKDIR /app
RUN apk add --no-cache python3 make g++ libc6-compat
COPY package*.json ./
RUN npm ci
COPY . .
ENV PUBLIC_API_BASE=/api
RUN npm run build && test -f build/index.html

# --- artifact: tylko pliki wynikowe, zero nginx ---
FROM busybox AS artifact
COPY --from=build /app/build /artifact
# brak CMD – to tylko „pudełko” z plikami
