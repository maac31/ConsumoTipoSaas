import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize, timeout } from 'rxjs';
import { AuthService } from '../../core/servicios/auth.service';
import { TareasService } from '../../core/servicios/tareas.service';
import { Tarea } from '../../shared/modelos/tareas.model';

@Component({
  selector: 'app-tareas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tareas.component.html',
  styleUrl: './tareas.component.css'
})
export class TareasComponent implements OnInit {
  usuario: string | null = null;

  cargando = false;
  errorMensaje: string | null = null;

  tareas: Tarea[] = [];
  nuevoTitulo = '';

  constructor(
    private readonly auth: AuthService,
    private readonly tareasService: TareasService,
    private readonly router: Router
  ) {}

  ngOnInit(): void {
    this.usuario = this.auth.obtenerUsuario();
    this.cargar();
  }

  logout(): void {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }

  cargar(): void {
    this.cargando = true;
    this.errorMensaje = null;

    this.tareasService.obtener()
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: (data) => { this.tareas = data ?? []; },
        error: (err) => {
          if (err?.status === 401) {
            this.auth.logout();
            this.router.navigateByUrl('/login');
            return;
          }
          if (err?.error?.mensaje) this.errorMensaje = err.error.mensaje;
          else this.errorMensaje = 'Error consultando tareas.';
        }
      });
  }

  crear(): void {
    const titulo = this.nuevoTitulo.trim();
    if (!titulo) return;

    this.cargando = true;
    this.errorMensaje = null;

    this.tareasService.crear({ titulo })
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: (t) => {
          this.tareas = [t, ...this.tareas];
          this.nuevoTitulo = '';
        },
        error: (err) => {
          if (err?.status === 401) {
            this.auth.logout();
            this.router.navigateByUrl('/login');
            return;
          }
          this.errorMensaje = err?.error?.mensaje ?? 'Error creando tarea.';
        }
      });
  }

  toggle(t: Tarea): void {
    this.cargando = true;
    this.errorMensaje = null;

    this.tareasService.actualizar(t.id, { titulo: t.titulo, completada: !t.completada })
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: (actualizada) => {
          this.tareas = this.tareas.map(x => x.id === actualizada.id ? actualizada : x);
        },
        error: (err) => {
          if (err?.status === 401) {
            this.auth.logout();
            this.router.navigateByUrl('/login');
            return;
          }
          this.errorMensaje = err?.error?.mensaje ?? 'Error actualizando tarea.';
        }
      });
  }

  editarTitulo(t: Tarea, nuevo: string): void {
    const titulo = nuevo.trim();
    if (!titulo || titulo === t.titulo) return;

    this.cargando = true;
    this.errorMensaje = null;

    this.tareasService.actualizar(t.id, { titulo, completada: t.completada })
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: (actualizada) => {
          this.tareas = this.tareas.map(x => x.id === actualizada.id ? actualizada : x);
        },
        error: (err) => {
          if (err?.status === 401) {
            this.auth.logout();
            this.router.navigateByUrl('/login');
            return;
          }
          this.errorMensaje = err?.error?.mensaje ?? 'Error editando tarea.';
        }
      });
  }

  eliminar(t: Tarea): void {
    this.cargando = true;
    this.errorMensaje = null;

    this.tareasService.eliminar(t.id)
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: () => {
          this.tareas = this.tareas.filter(x => x.id !== t.id);
        },
        error: (err) => {
          if (err?.status === 401) {
            this.auth.logout();
            this.router.navigateByUrl('/login');
            return;
          }
          this.errorMensaje = err?.error?.mensaje ?? 'Error eliminando tarea.';
        }
      });
  }
}
