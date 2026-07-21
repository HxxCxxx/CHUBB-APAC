# Build stage - compiles the Vite/React app
FROM node:lts-alpine AS build
WORKDIR /src

# install deps as a distinct, cacheable layer
COPY package.json package-lock.json ./
RUN npm ci

# copy everything else and build
COPY . .
RUN npm run build

# runtime image - just static files served by nginx
FROM nginx:alpine AS runtime
COPY --from=build /src/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
