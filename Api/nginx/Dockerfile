
# syntax=docker/dockerfile:1
ARG NGINX_TAG=1.27-alpine
ARG VTS_MODULE_VERSION=v0.2.2
 
FROM nginx:${NGINX_TAG} AS builder
ARG VTS_MODULE_VERSION
 
RUN apk add --no-cache \
      gcc make libc-dev pcre-dev pcre2-dev zlib-dev linux-headers openssl-dev git curl
 
# Build the module against the exact nginx source + configure arguments used
# to build this base image, so the resulting .so is ABI-compatible.
RUN set -eux; \
    NGINX_VER="$(nginx -v 2>&1 | sed 's/^.*nginx\///')"; \
    CONFARGS="$(nginx -V 2>&1 | sed -n 's/^.*arguments: //p')"; \
    curl -fSL "http://nginx.org/download/nginx-${NGINX_VER}.tar.gz" -o /tmp/nginx.tar.gz; \
    tar zxf /tmp/nginx.tar.gz -C /tmp; \
    git clone --depth 1 --branch "${VTS_MODULE_VERSION}" \
      https://github.com/vozlt/nginx-module-vts.git /tmp/nginx-module-vts; \
    cd "/tmp/nginx-${NGINX_VER}"; \
    eval ./configure ${CONFARGS} --add-dynamic-module=/tmp/nginx-module-vts; \
    make modules; \
    mkdir -p /out; \
    cp objs/ngx_http_vhost_traffic_status_module.so /out/
 
FROM nginx:${NGINX_TAG}
COPY --from=builder /out/ngx_http_vhost_traffic_status_module.so /usr/lib/nginx/modules/
 