import { Component, inject, signal } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { AlumnoService } from '../../../services/alumno.service';
import { AlumnoDetail } from '../alumno-detail/alumno-detail';
import { RouterLink } from '@angular/router';

@Component({
  imports: [AsyncPipe, AlumnoDetail,RouterLink],
  selector: 'app-alumno-tabla',
  styleUrl: './alumno-tabla.css',
  templateUrl: './alumno-tabla.html',
})
export class AlumnoTabla {

  protected readonly alumnos$ =
    inject(AlumnoService).obtenerTodos();
    
    alumnoSeleccionado = signal<number | null>(null);

    mostrarDetalle(id: number){
      this.alumnoSeleccionado.update(
        actual => actual === id ? null : id
      )
    }
}
