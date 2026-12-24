# ---------- build ----------
FROM node:22-alpine AS build
WORKDIR /app

# Dépendances d'abord, pour profiter du cache Docker.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN npm run build

# ---------- runtime ----------
FROM nginx:1.27-alpine
COPY nginx.conf /etc/nginx/templates/default.conf.template
COPY --from=build /app/dist/chatbot-diabete-frontend/browser /usr/share/nginx/html

# Adresse du backend, modifiable au lancement du conteneur.
ENV API_URL=http://api:8080
EXPOSE 80
