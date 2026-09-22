// Writes public/env.js from the repo-root .env, so `npm start` gets the same runtime config the
// Docker image generates on container start (docker/40-generate-env-js.sh). Only public values
// belong here — everything in env.js is downloaded by the browser.
import { existsSync, writeFileSync } from 'node:fs';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const frontendRoot = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const envPath = resolve(frontendRoot, '..', '.env');

if (existsSync(envPath)) {
  process.loadEnvFile(envPath);
} else {
  console.warn(`[generate-env] ${envPath} not found — copy .env.example to .env in the repo root.`);
}

const runtimeEnv = {
  apiUrl: process.env.WEB_API_URL ?? '',
  stripePublishableKey: process.env.STRIPE_PUBLISHABLE_KEY ?? '',
  sentryDsn: process.env.SENTRY_DSN_WEB ?? '',
  sentryEnvironment: process.env.WEB_SENTRY_ENVIRONMENT ?? 'development',
};

writeFileSync(
  resolve(frontendRoot, 'public', 'env.js'),
  `window.__env = ${JSON.stringify(runtimeEnv, null, 2)};\n`,
);

console.log(`[generate-env] public/env.js written (apiUrl: ${runtimeEnv.apiUrl || '<empty>'})`);
