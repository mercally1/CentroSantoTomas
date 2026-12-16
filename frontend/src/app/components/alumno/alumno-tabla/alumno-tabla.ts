import { Component, inject, signal } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { AlumnoService } from '../../../services/alumno.service';
import { AlumnoDetail } from '../alumno-detail/alumno-detail';
import { Router, RouterLink } from '@angular/router';

@Component({
  imports: [AsyncPipe, AlumnoDetail,RouterLink],
  selector: 'app-alumno-tabla',
  styleUrl: './alumno-tabla.css',
  templateUrl: './alumno-tabla.html',
})
export class AlumnoTabla {

  protected readonly alumnos$ =
    inject(AlumnoService).obtenerTodos();

    protected readonly router = inject(Router);
    
    alumnoSeleccionado = signal<number | null>(null);

    mostrarDetalle(id: number){
      this.alumnoSeleccionado.update(
        actual => actual === id ? null : id
      )
    }

    protected irAEditar(id: number): void {
    void this.router.navigate(['/alumnos/editar', id]);
  }
}
