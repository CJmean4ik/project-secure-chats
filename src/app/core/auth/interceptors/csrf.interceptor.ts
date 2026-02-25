import { HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../auth.service';
import { API_BASE } from '../../api/api.config';

const MUTATING_METHODS = ['POST', 'PUT', 'PATCH', 'DELETE'];

function isApiRequest(req: HttpRequest<unknown>): boolean {
  return req.url.startsWith(API_BASE) || req.url.includes(API_BASE);
}

export const csrfInterceptor: HttpInterceptorFn = (req, next) => {
  if (!isApiRequest(req)) return next(req);

  const auth = inject(AuthService);
  let cloned = req.clone({
    withCredentials: true,
  });

  if (MUTATING_METHODS.includes(req.method)) {
    const token = auth.getCsrfToken();
    if (token) {
      cloned = cloned.clone({
        setHeaders: { 'X-CSRF-TOKEN': token },
      });
    }
  }

  return next(cloned);
};
