import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const plantInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const plantId = authService.currentPlantId();

  if (plantId) {
    const authReq = req.clone({
      setHeaders: {
        'X-Plant-Id': plantId
      }
    });
    return next(authReq);
  }

  return next(req);
};
