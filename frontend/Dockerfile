# 1) Build Angular
# FROM node:20-alpine AS build
# 1) Build Angular using Node 20 from MCR (Ubuntu-based devcontainer)
FROM mcr.microsoft.com/devcontainers/javascript-node:20 AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci || npm install
COPY . .
RUN npm run build



# # 2) Serve with NGINX + proxy
# FROM nginx:alpine
# 2) Serve with NGINX from MCR (no Docker Hub)
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine
RUN apk add --no-cache nginx
# COPY --from=build /app/dist/frontend /usr/share/nginx/html
# COPY --from=build /app/dist/ /usr/share/nginx/html/
# COPY --from=build /app/dist/frontend/ /usr/share/nginx/html/
COPY --from=build /app/dist/frontend/browser/ /usr/share/nginx/html/
# COPY --from=build /app/dist/frontend/index.html /usr/share/nginx/html/index.html
# COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY nginx.conf /etc/nginx/http.d/default.conf
EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]




# # 1) Build
# FROM node:20-alpine AS build
# WORKDIR /app
# COPY package*.json ./
# RUN npm ci
# COPY . .
# RUN npm run build

# # 2) Serve with NGINX
# FROM nginx:alpine
# COPY --from=build /app/dist/frontend /usr/share/nginx/html
# # default env.js if not overridden (can be replaced via ConfigMap/volume)
# COPY src/env.js /usr/share/nginx/html/env.js
# RUN printf "server { listen 80; root /usr/share/nginx/html; location / {\n try_files $uri $uri/ /index.html;\n }\n }\n" > /etc/nginx/conf.d/default.conf
# EXPOSE 80