import { PUBLIC_API_BASE } from '$env/static/public';

function ensureBase(url: string | undefined) {
  const u = (url ?? '').trim();
  if (!u) return '/';                 // dev bez proxy → będzie /api/...
  return u.endsWith('/') ? u : u + '/';
}

export const API_BASE = ensureBase(PUBLIC_API_BASE);

export const LIVE_METRICS_ENDPOINT = `${API_BASE}api/live`;
export const STATIC_METRICS_ENDPOINT = `${API_BASE}api/static-metrics`;
