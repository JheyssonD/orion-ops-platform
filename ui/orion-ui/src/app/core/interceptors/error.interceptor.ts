import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { NotificationService } from '../services/notification.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notificationService = inject(NotificationService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let title = 'Error de Sistema';
      let message = 'Ha ocurrido un error inesperado. Por favor, reintente.';
      let instance = '';

      if (error.status === 0) {
        title = 'Error de Conexión';
        message = 'No se pudo establecer conexión con el servidor industrial.';
      } else if (error.error && typeof error.error === 'object') {
        // RFC 7807 Problem Details
        const problem = error.error;
        title = problem.title || title;
        message = problem.detail || message;
        instance = problem.instance || '';

        // If there are validation errors, append them
        if (problem.errors) {
          const validationMsgs = Object.values(problem.errors).flat();
          if (validationMsgs.length > 0) {
            message = validationMsgs.join('. ');
          }
        }
      }

      notificationService.error(title, message, instance);
      
      return throwError(() => error);
    })
  );
};
