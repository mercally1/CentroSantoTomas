import { Component, inject } from '@angular/core';
import { MaestroService } from '../../../services/maestro.service';

type NuevoMaestro = Parameters<MaestroService['crear']>[0];

@Component({
  imports: [],
  selector: 'app-new-maestro',
  standalone : true,
  styleUrl: './new-maestro.css',
  templateUrl: './new-maestro.html',
})
export class NewMaestro { 
  private maestroService = inject(MaestroService);

  mostrarForm = false;

crearMaestro(maestro: NuevoMaestro) {
  this.maestroService['crear'](maestro).subscribe({
    next: () => {
      this.mostrarForm = false;
    },
    error: (e: unknown) => console.error('No se pudo crear el maestro', e),
  });
}
}
