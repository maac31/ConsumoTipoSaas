import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { LoginRequest, LoginResponse } from '../../shared/modelos/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly baseUrl = '/api/auth';
  private readonly claveToken = 'token_baas';
  private readonly claveUsuario = 'usuario_baas';

  constructor(private readonly http: HttpClient) {}

  login(data: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/login`, data).pipe(
      tap((res) => {
        localStorage.setItem(this.claveToken, res.token);
        localStorage.setItem(this.claveUsuario, res.nombreUsuario);
      })
    );
  }

  logout(): void {
    localStorage.removeItem(this.claveToken);
    localStorage.removeItem(this.claveUsuario);
  }

  obtenerToken(): string | null {
    return localStorage.getItem(this.claveToken);
  }

  estaLogueado(): boolean {
    return !!this.obtenerToken();
  }

  obtenerUsuario(): string | null {
    return localStorage.getItem(this.claveUsuario);
  }
}
