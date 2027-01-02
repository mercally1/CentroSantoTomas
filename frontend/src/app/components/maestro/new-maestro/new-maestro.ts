import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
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
  private route = inject(ActivatedRoute);
  protected readonly isEditMode = signal(!!this.route.snapshot.paramMap.get('id'));

    form = inject(FormBuilder).nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    phoneNumber: ['', [Validators.required, Validators.pattern(/^[267]\d{3} \d{4}$/)]],
    email: ['', [Validators.required, Validators.email, Validators.pattern(/^[^@\s]+@[^@\s]+\.[^@\s]{2,}$/)]],
    address: [''],
    birthDate: ['', [Validators.required, Validators.pattern(/^\d{2}\/\d{2}\/\d{4}$/)]],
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

  const datos = this.form.getRawValue();
  const [dia, mes, anio] = datos.birthDate.split('/');
  const iso = `${anio}-${mes}-${dia}`;
  const fecha = new Date(iso);

if (isNaN(fecha.getTime()) || fecha.toISOString().slice(0, 10) !== iso) {
  alert('La fecha no existe');
  return;
}

const maestro: NuevoMaestro = { ...datos, birthDate: iso };

  this.maestroService.crearMaestro(maestro).subscribe({
    next: () => this.router.navigate(['/maestros']),
    error: e => console.error('Respuesta de la API:', JSON.stringify(e.error, null, 2)),
  });
}

  cancelar() {
    this.router.navigate(['/maestros']);
  }

    formatearTelefono(event: Event) {
    const input = event.target as HTMLInputElement;
    const numeros = input.value.replace(/\D/g, '').slice(0, 8);
    const telefono = numeros.length > 4
      ? `${numeros.slice(0, 4)} ${numeros.slice(4)}`
      : numeros;

    this.form.controls.phoneNumber.setValue(telefono);
  }

  constructor() {
  const idMaestro = Number(this.route.snapshot.paramMap.get('id'));
  if (!idMaestro) return;

  this.maestroService.obtenerPorId(idMaestro).subscribe({
    next: m => {
      console.log('maestro recibido', m);
      this.form.patchValue({
        ...m,
        birthDate: String(m.birthDate).slice(0, 10).split('-').reverse().join('/'),
      });
      (document.getElementById('sexo') as HTMLInputElement).value =
        m.gender === 'H' ? 'Hombre' : m.gender === 'M' ? 'Mujer' : '';
    },
    error: e => console.error('No se pudo cargar el maestro', e),
  });
}
}
