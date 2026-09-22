#!/bin/sh
# Runs on container start (nginx image's /docker-entrypoint.d hook): writes env.js from the
# container's environment — the Docker counterpart of scripts/generate-env.mjs.
set -eu

: "${WEB_API_URL:?WEB_API_URL must be set}"
export STRIPE_PUBLISHABLE_KEY="${STRIPE_PUBLISHABLE_KEY:-}"
export SENTRY_DSN_WEB="${SENTRY_DSN_WEB:-}"
export WEB_SENTRY_ENVIRONMENT="${WEB_SENTRY_ENVIRONMENT:-development}"

# Explicit variable list so no other `$...` in the template is touched
envsubst '${WEB_API_URL} ${STRIPE_PUBLISHABLE_KEY} ${SENTRY_DSN_WEB} ${WEB_SENTRY_ENVIRONMENT}' \
  < /etc/detailly/env.js.template \
  > /usr/share/nginx/html/env.js

echo "40-generate-env-js.sh: env.js written (apiUrl: $WEB_API_URL)"
