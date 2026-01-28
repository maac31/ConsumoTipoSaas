import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize, timeout } from 'rxjs';
import { AuthService } from '../../core/servicios/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  nombreUsuario = '';
  password = '';

  cargando = false;
  errorMensaje: string | null = null;

  constructor(private readonly auth: AuthService, private readonly router: Router) {}

  entrar(): void {
    const usuario = this.nombreUsuario.trim();
    const pass = this.password;

    if (!usuario || !pass) {
      this.errorMensaje = 'Usuario y contraseña son obligatorios.';
      return;
    }

    this.cargando = true;
    this.errorMensaje = null;

    this.auth.login({ nombreUsuario: usuario, password: pass })
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: () => this.router.navigateByUrl('/tareas'),
        error: (err) => {
          if (err?.name === 'TimeoutError') this.errorMensaje = 'La consulta tardó demasiado.';
          else if (err?.status === 401) this.errorMensaje = 'Credenciales inválidas.';
          else if (err?.error?.mensaje) this.errorMensaje = err.error.mensaje;
          else this.errorMensaje = 'Error haciendo login.';
        }
      });
  }
}
