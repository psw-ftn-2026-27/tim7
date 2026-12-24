# Build context is frontend/ (see compose.yaml in the repository root).

# Build stage: Node.js installs the locked dependencies and runs the production build.
FROM node:24-alpine AS build
WORKDIR /src
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build

# Runtime stage: nginx with only the built application and its config, no Node.js, no node_modules, no source code.
FROM nginx:stable-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist/explorer/browser /usr/share/nginx/html
