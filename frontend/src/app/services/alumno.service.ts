import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Alumno } from "../models/alumno/alumno.model";

@Injectable({ providedIn: 'root'})
export class AlumnoService {
    
    private readonly http = inject(HttpClient);
    private readonly apiUrl = 'http://localhost:5191/api/alumno/';

    obtenerTodos(): Observable<Alumno[]> {
        return this.http.get<Alumno[]>(this.apiUrl)
    }

    obtenerPorId(id: number): Observable<Alumno> {
        return this.http.get<Alumno>(`${this.apiUrl}${id}`)
    }

    crearAlumno(datos: Pick<Alumno, 'firstName'| 'lastName'|'grade'>):
    Observable<Alumno>{
        return this.http.post<Alumno>(this.apiUrl, datos)
    }

    actualizarAlumno(id: number, alumno: any) {
    return this.http.put(`${this.apiUrl}${id}`, alumno); // O patch según tu API
    }

    eliminar(id: number) {
    return this.http.delete<void>(`${this.apiUrl}${id}`);
    }

}