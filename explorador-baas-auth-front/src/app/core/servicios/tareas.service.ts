import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Tarea, TareaActualizar, TareaCrear } from '../../shared/modelos/tareas.model';

@Injectable({
  providedIn: 'root'
})
export class TareasService {
  private readonly baseUrl = '/api/tareas';

  constructor(private readonly http: HttpClient) {}

  obtener(): Observable<Tarea[]> {
    return this.http.get<Tarea[]>(this.baseUrl);
  }

  crear(data: TareaCrear): Observable<Tarea> {
    return this.http.post<Tarea>(this.baseUrl, data);
  }

  actualizar(id: number, data: TareaActualizar): Observable<Tarea> {
    return this.http.put<Tarea>(`${this.baseUrl}/${id}`, data);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
