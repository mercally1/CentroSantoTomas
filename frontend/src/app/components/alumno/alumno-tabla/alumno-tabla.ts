import { Component, inject, signal } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { AlumnoService } from '../../../services/alumno.service';
import { AlumnoDetail } from '../alumno-detail/alumno-detail';
import { Router, RouterLink } from '@angular/router';
import { Subject, startWith, switchMap } from 'rxjs';

@Component({
  imports: [AsyncPipe, AlumnoDetail,RouterLink],
  selector: 'app-alumno-tabla',
  styleUrl: './alumno-tabla.css',
  templateUrl: './alumno-tabla.html',
})
export class AlumnoTabla {

  protected readonly alumnoService = inject(AlumnoService);
  private readonly recargarAlumnos$ = new Subject<void>();
  protected readonly alumnos$ = this.recargarAlumnos$.pipe(
    startWith(undefined),
    switchMap(() => this.alumnoService.obtenerTodos())
  );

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

    //#region Metodo eliminar
    eliminarAlumno(id: number): void {
    const confirmado = window.confirm(
      `¿Deseas eliminar al alumno con ID ${id}?`
    );

    if (!confirmado) {
      return;
    }

    this.alumnoService.eliminar(id).subscribe({
      next: () => {
        this.recargarAlumnos$.next();
      },
      error: () => {
        window.alert('No se pudo eliminar el alumno. Vuelve a cargar el listado.');
      }
    });
  }
  //#endregion
}
