import {
  HttpInterceptorFn,
  HttpRequest,
  HttpErrorResponse,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../auth.service';
import { API_BASE } from '../../api/api.config';

function isRefreshRequest(req: HttpRequest<unknown>): boolean {
  return req.url.includes(`${API_BASE}/user/refresh`);
}

function isMeRequest(req: HttpRequest<unknown>): boolean {
  return req.url.includes(`${API_BASE}/user/me`);
}

export const authRefreshInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith(API_BASE) && !req.url.includes(API_BASE)) {
    return next(req);
  }

  const auth = inject(AuthService);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 401 && !isRefreshRequest(req) && !isMeRequest(req)) {
        return auth.refresh().pipe(
          switchMap((res) => {
            if (res.isSuccess) {
              return next(req);
            }
            auth.logout();
            return throwError(() => err);
          }),
          catchError(() => {
            auth.logout();
            return throwError(() => err);
          }),
        );
      }
      return throwError(() => err);
    }),
  );
};
