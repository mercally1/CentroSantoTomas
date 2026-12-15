import { Component, inject,signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AlumnoService } from '../../../services/alumno.service';

@Component({
  imports: [FormsModule,RouterLink],
  selector: 'app-new-alumno',
  styleUrl: './new-alumno.css',
  templateUrl: './new-alumno.html',
})
export class NewAlumno {
  private readonly alumnoService = inject(AlumnoService);
  private readonly router =inject(Router);

  protected datos = { firstName: '', lastName: '', grade: ''};
  protected readonly guardando = signal(false)
  protected readonly error = signal('')

  protected guardar(formulario: NgForm): void {
    if (this.guardando()) return;

    const alumno = {
      firstName : this.datos.firstName.trim(),
      lastName : this.datos.lastName.trim(),
      grade : this.datos.grade.trim()
    }

    if (formulario.invalid || !alumno.firstName || !alumno.lastName || !alumno.grade){
      this.error.set('Complete el nombre, el apellido y el grado.');
      return
    }

    this.error.set('');
    this.guardando.set(true);

    this.alumnoService.crearAlumno(alumno).subscribe({
      next: () => {
        void this.router.navigateByUrl('/alumnos');
      },
      error: ()=> {
        this.guardando.set(false);
        this.error.set('No se pudo guardar el alumno. Revisa los datos y la conexión con la API.');
      },
    });
  }
}
