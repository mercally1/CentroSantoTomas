import { AsyncPipe, DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Observable, Subject, startWith, switchMap } from 'rxjs';
import { MaestroService } from '../../../services/maestro.service';
import { NewMaestro } from '../new-maestro/new-maestro';

@Component({
  imports: [AsyncPipe, DatePipe, NewMaestro, RouterLink],
  selector: 'app-maestro-table',
  styleUrl: './maestro-table.css',
  templateUrl: './maestro-table.html',    
})

export class MaestroTable {
  protected readonly maestroService = inject(MaestroService);
  protected readonly router = inject(Router);

  private readonly recargarMaestros$ = new Subject<void>();
  protected readonly maestros$ = this.recargarMaestros$.pipe(
    startWith(undefined),
    switchMap(() => this.maestroService.obtenerTodos())
  );

  maestroSeleccionado = signal<any | null>(null);

  verDetalle(maestro: any) {
    this.maestroSeleccionado.set(maestro);
  }

  cerrarDetalle() {
    this.maestroSeleccionado.set(null);
  }

  mostrarDetalle(id: number): void {
    this.maestroSeleccionado.update(actual => (actual === id ? null : id));
  }

  protected irAEditar(id: number): void {
    void this.router.navigate(['/maestros/editar', id]);
  }

  //#region Metodo eliminar
  eliminarMaestro(id: number): void {
    const confirmado = window.confirm(`¿Deseas eliminar al maestro con ID ${id}?`);

    if (!confirmado) {
      return;
    }

    const eliminacion$ = this.maestroService['eliminar'](id) as unknown as Observable<unknown>;

    eliminacion$.subscribe({
      next: () => {
        this.recargarMaestros$.next();
      },
      error: () => {
        window.alert('No se pudo eliminar el maestro. Vuelve a cargar el listado.');
      }
    });
  }
  //#endregion

    actualizar(id: number) {
    this.router.navigate(['/maestros/editar', id]);
  }

  borrar(id: number) {
  if (!confirm(`¿Seguro que quieres borrar?`)) return;

  this.maestroService['borrarMaestro'](id).subscribe({
    next: () => {
      this.recargarMaestros$.next();  // recarga la tabla
      this.cerrarDetalle();
    },
    error: (e: unknown) => {
      console.error('No se pudo borrar', e);
      alert('No se pudo borrar el maestro');
    },
  });
}
}
