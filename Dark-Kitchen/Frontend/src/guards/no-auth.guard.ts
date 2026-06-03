import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';

export const noAuthGuard: CanActivateFn = () => {
  const router = inject(Router);
  if (!localStorage.getItem('token')) return true;
  router.navigate(['/home']);
  return false;
};
