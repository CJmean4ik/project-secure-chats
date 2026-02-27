export const API_CONFIG = {
  baseUrl: 'http://localhost:5044',
  apiPrefix: '/api/v1',
} as const;

export const API_BASE = `${API_CONFIG.baseUrl}${API_CONFIG.apiPrefix}`;
