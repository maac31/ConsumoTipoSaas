import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../servicios/auth.service';

export const interceptorAuth: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.obtenerToken();

  
  if (!token) return next(req);

  const reqAuth = req.clone({
    setHeaders: { Authorization: `Bearer ${token}` }
  });

  return next(reqAuth);
};
