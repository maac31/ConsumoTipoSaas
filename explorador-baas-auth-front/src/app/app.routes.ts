import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { TareasComponent } from './pages/tareas/tareas.component';
import { authGuard } from './core/guards/auth-guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'tareas' },

  { path: 'login', component: LoginComponent },
  { path: 'tareas', component: TareasComponent, canActivate: [authGuard] },

  { path: '**', redirectTo: 'tareas' }
];
