export function getApiBase(): string {
  const raw = (window as any).__API_BASE__ ?? '/api';
  // normalize: ensure it starts with "/" and has no trailing "/"
  let base = String(raw);
  if (!base.startsWith('/')) base = '/' + base;
  if (base.endsWith('/')) base = base.slice(0, -1);
  return base; // e.g. "/api"
}
