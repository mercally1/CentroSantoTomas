import { AsyncPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { catchError, map, of, switchMap } from 'rxjs';
import { AlumnoService } from '../../../services/alumno.service';

@Component({
  selector: 'app-alumno-detail',
  imports: [AsyncPipe, RouterLink],
  styleUrl: './alumno-detail.css',
  templateUrl: './alumno-detail.html',
})
export class AlumnoDetail {
  private readonly route = inject(ActivatedRoute);
  private readonly alumnoService = inject(AlumnoService);

  protected readonly detalle$ = this.route.paramMap.pipe(
    switchMap(params => {
      const id = Number(params.get('id'));

      if (!Number.isSafeInteger(id) || id <= 0) {
        return of({ alumno: null, error: 'El ID del alumno debe ser un entero positivo.' });
      }

      return this.alumnoService.obtenerPorId(id).pipe(
        map(alumno => ({ alumno, error: '' })),
        catchError((error: HttpErrorResponse) =>
          of({
            alumno: null,
            error: error.status === 404
              ? 'No se encontro al alumno.'
              : 'No se pudo cargar el alumno',
          }),
        ),
      );
    })
  );
}
