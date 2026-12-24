import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  // Sans jeton (connexion, inscription), un 401 est une erreur normale gérée par la page.
  if (!token) {
    return next(req);
  }

  const authorizedReq = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });

  return next(authorizedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        authService.handleUnauthorized();
      }
      return throwError(() => error);
    })
  );
};
