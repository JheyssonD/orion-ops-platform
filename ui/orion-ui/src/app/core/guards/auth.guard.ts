import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

/**
 * AuthGuard — Protege cualquier ruta que requiera sesión activa.
 * Si el usuario no está autenticado, redirige a /login.
 * DME §07: "Toda operación requiere TenantId (read/write/event)"
 */
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/login']);
};
