import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const roleGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const requiredRoles: string[] = route.data?.['roles'] ?? [];
  const currentUser = authService.getCurrentUser();

  if (!currentUser) {
    router.navigate(['/auth/login']);
    return false;
  }

  if (requiredRoles.length === 0 || requiredRoles.includes(currentUser.role)) {
    return true;
  }

  router.navigate(['/dashboard']);
  return false;
};
