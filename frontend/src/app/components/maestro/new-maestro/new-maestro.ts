import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { MaestroService } from '../../../services/maestro.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

type NuevoMaestro = Parameters<MaestroService['crearMaestro']>[0];

@Component({
  imports: [ReactiveFormsModule, ],
  selector: 'app-new-maestro',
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
    gender: ['', Validators.required],
  });

  guardar() {
  const sexo = (document.getElementById('sexo') as HTMLInputElement).value.trim();
  this.form.controls.gender.setValue(
    sexo === 'Hombre' ? 'H' : sexo === 'Mujer' ? 'M' : ''
  );

  console.log('guardar', this.form.getRawValue(), this.form.status);

  if (this.form.invalid) {
    const fallan = Object.entries(this.form.controls)
      .filter(([, c]) => c.invalid)
      .map(([nombre]) => nombre);
    alert('Revisa: ' + fallan.join(', '));
    return;
  }

  const maestro: NuevoMaestro = this.form.getRawValue();

  this.maestroService.crearMaestro(maestro).subscribe({
    next: () => this.router.navigate(['/maestros']),
    error: e => console.error('Respuesta de la API:', JSON.stringify(e.error, null, 2)),
  });
}

  cancelar() {
    this.router.navigate(['/maestros']);
  }
}
