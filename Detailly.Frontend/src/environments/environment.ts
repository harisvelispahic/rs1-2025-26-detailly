/**
 * Runtime configuration, read from `window.__env` which `env.js` sets before the app bundle loads.
 *
 * env.js is generated from the repo-root `.env`, so values change without rebuilding:
 *   - `npm start`  → scripts/generate-env.mjs writes public/env.js (prestart hook)
 *   - Docker       → docker/40-generate-env-js.sh writes it from container env vars on startup
 */
interface RuntimeEnv {
  apiUrl: string;
  stripePublishableKey: string;
  sentryDsn: string;
  sentryEnvironment: string;
}

declare global {
  interface Window {
    __env?: Partial<RuntimeEnv>;
  }
}

const runtimeEnv = window.__env ?? {};

if (!runtimeEnv.apiUrl) {
  throw new Error(
    'Missing runtime config: env.js did not set apiUrl. ' +
      'Run the app with `npm start` (generates public/env.js from the repo-root .env) ' +
      'or set WEB_API_URL on the Docker container.',
  );
}

export const environment = {
  apiUrl: runtimeEnv.apiUrl,
  stripePublishableKey: runtimeEnv.stripePublishableKey ?? '',
  sentryDsn: runtimeEnv.sentryDsn ?? '',
  sentryEnvironment: runtimeEnv.sentryEnvironment ?? 'development',
  sentryRelease: 'detailly-frontend@1.0.0',
};
