import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { MaestroService } from '../../../services/maestro.service';
import { FormBuilder, Validators } from '@angular/forms';

type NuevoMaestro = Parameters<MaestroService['crearMaestro']>[0];

@Component({
  imports: [],
  selector: 'app-new-maestro',
  standalone : true,
  styleUrl: './new-maestro.css',
  templateUrl: './new-maestro.html',
})
export class NewMaestro { 
  private maestroService = inject(MaestroService);
  private router = inject(Router);

  form = inject(FormBuilder).nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    phoneNumber: [''],
    email: ['', [Validators.required, Validators.email]],
    address: [''],
    birthDate: ['', Validators.required],
    genre: ['', Validators.required],
  });

  guardar() {
    if (this.form.invalid) {
      alert('Revisa los campos obligatorios');
      return;
    }

    const maestro: NuevoMaestro = {
      ...this.form.getRawValue(),
      birthDate: new Date(this.form.controls.birthDate.value),
    };

    this.maestroService.crearMaestro(maestro).subscribe({
      next: () => this.router.navigate(['/maestros']),
      error: e => console.error('No se pudo crear el maestro', e),
    });
  }

  cancelar() {
    this.router.navigate(['/maestros']);
  }
}
