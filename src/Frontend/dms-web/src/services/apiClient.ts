const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '';

type ErrorBody = {
  message?: string;
};

export class AuthError extends Error {
  readonly status = 401;

  constructor(message = 'Unauthorized') {
    super(message);
    this.name = 'AuthError';
  }
}

let csrfToken: string | null = null;
let csrfFetchPromise: Promise<string> | null = null;
let onUnauthorized: (() => void) | null = null;

export function setUnauthorizedHandler(handler: (() => void) | null): void {
  onUnauthorized = handler;
}

export function clearCsrfToken(): void {
  csrfToken = null;
  csrfFetchPromise = null;
}

async function parseError(response: Response): Promise<Error> {
  try {
    const body = (await response.json()) as ErrorBody;
    if (body.message) {
      return new Error(body.message);
    }
  } catch {
    // Response body was not JSON or had no message.
  }

  return new Error(`Request failed with status ${response.status}`);
}

function isAntiforgeryError(error: Error): boolean {
  return /antiforgery/i.test(error.message);
}

async function fetchCsrfToken(forceRefresh = false): Promise<string> {
  if (!forceRefresh && csrfToken) {
    return csrfToken;
  }

  if (!forceRefresh && csrfFetchPromise) {
    return csrfFetchPromise;
  }

  csrfFetchPromise = (async () => {
    const response = await fetch(`${API_BASE_URL}/api/auth/csrf`, {
      method: 'GET',
      credentials: 'include',
    });

    if (!response.ok) {
      throw await parseError(response);
    }

    const body = (await response.json()) as { token?: string };
    if (!body.token) {
      throw new Error('CSRF token was not returned by the server.');
    }

    csrfToken = body.token;
    return csrfToken;
  })();

  try {
    return await csrfFetchPromise;
  } finally {
    csrfFetchPromise = null;
  }
}

export async function ensureCsrfToken(forceRefresh = false): Promise<string> {
  if (forceRefresh) {
    clearCsrfToken();
  }

  return fetchCsrfToken(forceRefresh);
}

function isMutatingMethod(method: string): boolean {
  return (
    method === 'POST' ||
    method === 'PUT' ||
    method === 'PATCH' ||
    method === 'DELETE'
  );
}

function isAuthProbePath(path: string): boolean {
  // 401 on these endpoints is expected when the user is not signed in.
  // Do not run the global unauthorized handler — it clears auth queries and
  // can cause an infinite refetch/spinner loop on the login page.
  return (
    path === '/api/auth/login' ||
    path.endsWith('/api/auth/login') ||
    path === '/api/auth/me' ||
    path.endsWith('/api/auth/me') ||
    path === '/api/auth/csrf' ||
    path.endsWith('/api/auth/csrf')
  );
}

async function requestOnce(
  method: string,
  path: string,
  body: unknown | undefined,
  forceCsrfRefresh: boolean,
): Promise<Response> {
  const headers = new Headers();
  if (body !== undefined) {
    headers.set('Content-Type', 'application/json');
  }

  if (isMutatingMethod(method)) {
    const token = await ensureCsrfToken(forceCsrfRefresh);
    headers.set('X-XSRF-TOKEN', token);
  }

  return fetch(`${API_BASE_URL}${path}`, {
    method,
    headers,
    credentials: 'include',
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });
}

async function request<T>(
  method: string,
  path: string,
  body?: unknown,
): Promise<T> {
  let response = await requestOnce(method, path, body, false);

  if (!response.ok && isMutatingMethod(method) && response.status === 400) {
    const error = await parseError(response.clone());
    if (isAntiforgeryError(error)) {
      // Tokens issued while anonymous become invalid after cookie login.
      clearCsrfToken();
      response = await requestOnce(method, path, body, true);
    }
  }

  if (!response.ok) {
    if (response.status === 401 && !isAuthProbePath(path)) {
      clearCsrfToken();
      onUnauthorized?.();
      const error = await parseError(response);
      throw new AuthError(error.message);
    }

    if (response.status === 401) {
      throw new AuthError((await parseError(response)).message);
    }

    throw await parseError(response);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  const text = await response.text();
  if (!text) {
    return undefined as T;
  }

  return JSON.parse(text) as T;
}

export async function apiGet<T>(path: string): Promise<T> {
  return request<T>('GET', path);
}

export async function apiPost<T>(path: string, body?: unknown): Promise<T> {
  return request<T>('POST', path, body);
}

export async function apiPut<T>(path: string, body?: unknown): Promise<T> {
  return request<T>('PUT', path, body);
}

export async function apiPatch<T>(path: string, body?: unknown): Promise<T> {
  return request<T>('PATCH', path, body);
}

export async function apiDelete<T = void>(path: string): Promise<T> {
  return request<T>('DELETE', path);
}

export function buildQuery(params: Record<string, string | undefined>): string {
  const search = new URLSearchParams();

  for (const [key, value] of Object.entries(params)) {
    if (value) {
      search.set(key, value);
    }
  }

  const query = search.toString();
  return query ? `?${query}` : '';
}
