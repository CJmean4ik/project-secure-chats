import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map, take } from 'rxjs';
import { AuthService } from '../auth.service';

export const guestGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isAuthenticated()) {
    return router.createUrlTree(['/chat']);
  }
  return auth.checkSession().pipe(
    take(1),
    map((ok) => (ok ? router.createUrlTree(['/chat']) : true)),
  );
};
