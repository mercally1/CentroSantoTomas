import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Maestro } from "../models/maestro/maestro.model";

@Injectable({providedIn: 'root'})
export class MaestroService{
  [x: string]: any;
    private readonly http= inject(HttpClient)
    private readonly apiUrl= 'http://localhost:5191/api/maestro/';

    obtenerTodos(): Observable<Maestro[]>{
        return this.http.get<Maestro[]>(this.apiUrl)
     }

     obtenerPorId(id: number): Observable<Maestro>{
        return this.http.get<Maestro>(`${this.apiUrl}${id}`)
     }

     crearMaestro(datos: Pick<Maestro, 'firstName' | 'lastName' | 'email' | 
                                        'phoneNumber' | 'address' | 'birthDate' | 'gender'>) {
                                            return this.http.post<Maestro>(this.apiUrl, datos)
                                        }

    actualizarMaestro(id: number, datos: Parameters<MaestroService['crearMaestro']>[0]) {
    return this.http.put(`${this.apiUrl}${id}`, datos);
    }
      
    borrarMaestro(id: number) {
    return this.http.delete<void>(`${this.apiUrl}${id}`);
    }
}