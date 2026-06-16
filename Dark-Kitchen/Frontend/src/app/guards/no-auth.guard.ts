import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from '../../core/session/session.service';

export const noAuthGuard: CanActivateFn = () => {
  const router = inject(Router);
  if (!inject(SessionService).isLoggedIn()) return true;
  router.navigate(['/home']);
  return false;
};
