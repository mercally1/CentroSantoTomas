import { Component, signal, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AsyncPipe } from '@angular/common';
import { AlumnoService } from './services/alumno.service';

@Component({
  imports: [RouterOutlet, AsyncPipe, RouterLink],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('santo-tomas-web');
  protected readonly alumnos$ = inject(AlumnoService).obtenerTodos();
}
