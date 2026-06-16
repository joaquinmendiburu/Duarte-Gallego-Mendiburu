import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from '../../core/session/session.service';

export const roleGuard = (allowedRoles: string[]): CanActivateFn => {
  return () => {
    const router = inject(Router);
    const session = inject(SessionService);

    if (!session.isLoggedIn()) {
      router.navigate(['/login']);
      return false;
    }

    if (session.hasAnyRole(allowedRoles)) return true;

    router.navigate(['/home']);
    return false;
  };
};
