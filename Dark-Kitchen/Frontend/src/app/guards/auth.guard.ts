import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from '../../core/session/session.service';

export const authGuard: CanActivateFn = () => {
  const router = inject(Router);
  if (inject(SessionService).isLoggedIn()) return true;
  router.navigate(['/login']);
  return false;
};
