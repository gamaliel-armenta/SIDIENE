import { goto } from '$app/navigation';
import { browser } from '$app/environment';
import { auth } from '../stores/auth.ts';
import { ApiError } from './errors.ts';

const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5063/api';

interface RequestOptions extends RequestInit {
  skipAuth?: boolean;
}

export async function apiFetch<T = unknown>(
  path: string,
  options: RequestOptions = {}
): Promise<T> {
  const { skipAuth, ...fetchOptions } = options;

  const token = browser ? localStorage.getItem('token') : null;

  const headers: HeadersInit = {
    'Content-Type': 'application/json',
    ...(token && !skipAuth ? { Authorization: `Bearer ${token}` } : {}),
    ...fetchOptions.headers,
  };

  let res: Response;
  try {
    res = await fetch(`${API_URL}${path}`, { ...fetchOptions, headers });
  } catch {
    throw new ApiError(0, 'No se pudo conectar con el servidor');
  }

  // 401: sesión expirada → logout y redirigir
  if (res.status === 401 && !skipAuth) {
    auth.logout();
    if (browser) goto('/login');
    throw new ApiError(401, 'Sesión expirada');
  }

  // 403: sin permisos
  if (res.status === 403) {
    throw new ApiError(403, 'No tienes permisos para esta acción');
  }

  // PDFs y otros binarios
  const contentType = res.headers.get('content-type') ?? '';
  if (contentType.includes('application/pdf') || contentType.includes('octet-stream')) {
    if (!res.ok) throw new ApiError(res.status, 'Error al descargar archivo');
    return (await res.blob()) as T;
  }

  // JSON normal
  const body = await res.json().catch(() => null);

  if (!res.ok) {
    throw new ApiError(
      res.status,
      body?.message ?? `Error ${res.status}`,
      body?.errors
    );
  }

  return body as T;
}