import { inject } from '@angular/core';
import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService, UserRole } from '../services/auth.service';

/**
 * RoleGuard — Protege rutas específicas por rol.
 * Uso en app.routes.ts: data: { roles: ['SystemAdmin'] }
 * Si el rol no tiene permisos, redirige a la raíz (dashboard).
 * DME §07.16: Segregación Contextual de Datos (RBAC + CBAC)
 */
export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const requiredRoles = route.data['roles'] as UserRole[];
  if (!requiredRoles || requiredRoles.length === 0) {
    return true;
  }

  const currentRole = auth.user()?.role;
  if (currentRole && requiredRoles.includes(currentRole)) {
    return true;
  }

  // Rol insuficiente → redirigir al dashboard sin exponer la ruta
  return router.createUrlTree(['/']);
};
