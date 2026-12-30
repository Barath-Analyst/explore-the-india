import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './api';

export const roleGuard: CanActivateFn = route => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const session = auth.session();
  const requiredRole = route.data['role'] as 'Admin' | 'User' | undefined;
  if (!session) return router.createUrlTree(['/login/user']);
  if (requiredRole && session.role !== requiredRole) {
    return router.createUrlTree([session.role === 'Admin' ? '/admin' : '/favourites']);
  }
  return true;
};
