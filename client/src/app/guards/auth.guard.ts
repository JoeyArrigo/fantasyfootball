import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = async () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // If we don't have auth state yet, check with the server
  if (!authService.isAuthenticated()) {
    const isAuth = await authService.checkAuth();
    if (!isAuth) {
      router.navigate(['/']);
      return false;
    }
  }

  return true;
};
