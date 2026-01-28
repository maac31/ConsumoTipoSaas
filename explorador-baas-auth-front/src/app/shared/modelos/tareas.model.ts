export interface Tarea {
  id: number;
  titulo: string;
  completada: boolean;
  fechaCreacionUtc: string;
}

export interface TareaCrear {
  titulo: string;
}

export interface TareaActualizar {
  titulo: string;
  completada: boolean;
}
