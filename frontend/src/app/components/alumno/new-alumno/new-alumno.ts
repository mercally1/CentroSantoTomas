import { Component, inject, signal, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, NgForm, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AlumnoService } from '../../../services/alumno.service';

@Component({
  imports: [FormsModule, ReactiveFormsModule, RouterLink],
  selector: 'app-new-alumno',
  standalone: true,
  styleUrl: './new-alumno.css',
  templateUrl: './new-alumno.html',
})
export class NewAlumno implements OnInit {
  private readonly alumnoService = inject(AlumnoService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);

  protected datos = { firstName: '', lastName: '', grade: '' };
  protected readonly guardando = signal(false);
  protected readonly error = signal('');
  protected readonly isEditMode = signal(false);

  public idAlumno: number | null = null;
  public modoEdicion = false;

  public myForm: FormGroup = this.fb.group({
    nombre: ['', [Validators.required, Validators.max(100)]],
    apellido: ['', [Validators.required, Validators.max(100)]],
    grado: [0, [Validators.required,Validators.min(1), Validators.max(2)]]
  });

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const idParam = params.get('id');

      if (idParam) {
        this.idAlumno = Number(idParam);
        this.modoEdicion = true;
        this.isEditMode.set(true);
        this.cargarDatos(this.idAlumno);
      }
    });
  }

  cargarDatos(id: number): void {
    this.guardando.set(true);
    this.alumnoService.obtenerPorId(id).subscribe({
      next: (alumnos) => {
        const alumno = Array.isArray(alumnos)
          ? alumnos.find((item: any) =>
              item.id === id || item.idAlumno === id || item.alumnoId === id
            )
          : (alumnos as any);

        if (!alumno) {
          this.guardando.set(false);
          this.error.set('No se pudo cargar la información del alumno.');
          return;
        }

        this.myForm.patchValue({
          nombre: alumno.nombre ?? alumno.firstName ?? '',
          apellido: alumno.apellido ?? alumno.lastName ?? '',
          grado: alumno.grado ?? alumno.grade ?? ''
        });
        this.datos = {
          firstName: alumno.nombre ?? alumno.firstName ?? '',
          lastName: alumno.apellido ?? alumno.lastName ?? '',
          grade: alumno.grado ?? alumno.grade ?? ''
        };
        this.guardando.set(false);
      },
      error: () => {
        this.guardando.set(false);
        this.error.set('No se pudo cargar la información del alumno.');
      }
    });
  }

  actualizar() {
    if (this.myForm.invalid) {
      this.myForm.markAllAsTouched(); // Marca todo para que se muestren los errores
      return;
    }

    const alumno = {
      firstName: this.myForm.value.nombre,
      lastName: this.myForm.value.apellido,
      grade: this.myForm.value.grado
    };

    this.guardando.set(true);

    if (this.modoEdicion && this.idAlumno !== null) {
      this.alumnoService.actualizarAlumno(this.idAlumno, alumno).subscribe({
        next: () => void this.router.navigate(['/alumnos']),
        error: () => {
          this.guardando.set(false);
          this.error.set('No se pudo actualizar el alumno.');
        }
      });
    } else {
      this.alumnoService.crearAlumno(alumno).subscribe({
        next: () => void this.router.navigate(['/alumnos']),
        error: () => {
          this.guardando.set(false);
          this.error.set('No se pudo guardar el alumno.');
        }
      });
    }
  }

  protected guardar(formulario: NgForm): void {
    if (this.guardando()) return;

    const alumno = {
      firstName: this.datos.firstName.trim(),
      lastName: this.datos.lastName.trim(),
      grade: this.datos.grade.trim()
    };

    if (formulario.invalid || !alumno.firstName || !alumno.lastName || !alumno.grade) {
      this.error.set('Complete el nombre, el apellido y el grado.');
      return;
    }

    this.error.set('');
    this.guardando.set(true);

    if (this.isEditMode() && this.idAlumno !== null) {
      this.alumnoService.actualizarAlumno(this.idAlumno, alumno).subscribe({
        next: () => void this.router.navigateByUrl('/alumnos'),
        error: () => {
          this.guardando.set(false);
          this.error.set('No se pudo actualizar el alumno. Revisa los datos.');
        }
      });
    } else {
      this.alumnoService.crearAlumno(alumno).subscribe({
        next: () => void this.router.navigateByUrl('/alumnos'),
        error: () => {
          this.guardando.set(false);
          this.error.set('No se pudo guardar el alumno. Revisa los datos y la conexión con la API.');
        }
      });
    }
  }
}
