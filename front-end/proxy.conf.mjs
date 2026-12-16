import { existsSync, readFileSync } from 'node:fs';
import { parseEnv } from 'node:util';

const local = new URL('./.env', import.meta.url);
const exemplo = new URL('./.env.example', import.meta.url);
const config = parseEnv(readFileSync(existsSync(local) ? local : exemplo, 'utf8'));
const target = process.env.API_URL ?? config.API_URL;
if (!URL.canParse(target) || !['http:', 'https:'].includes(new URL(target).protocol)) {
  throw new Error('Configure API_URL com uma URL HTTP ou HTTPS válida no .env.');
}

export default {
  '/api/**': { target, changeOrigin: true, rewrite: (path) => path.replace(/^\/api/, '') },
};
