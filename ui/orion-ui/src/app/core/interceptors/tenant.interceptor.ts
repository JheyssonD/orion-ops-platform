import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const tenantInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const tenantId = authService.currentTenantId();

  if (tenantId) {
    const authReq = req.clone({
      setHeaders: {
        'X-Tenant-Id': tenantId
      }
    });
    return next(authReq);
  }

  return next(req);
};
