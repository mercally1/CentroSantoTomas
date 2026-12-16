import { Routes } from '@angular/router';
import { AlumnoDetail } from './components/alumno/alumno-detail/alumno-detail';
import { AlumnoTabla } from './components/alumno/alumno-tabla/alumno-tabla';
import { NewAlumno } from './components/alumno/new-alumno/new-alumno';

export const routes: Routes = [
    {
        path: 'inicio',
        redirectTo: '/',
        pathMatch: 'full'
    },
    {
        path: 'alumnos', 
        component: AlumnoTabla
    },
    { 
        path: 'alumnos/nuevo', 
        component: NewAlumno
    },
    {
        path: 'alumnos/:id', 
        component: AlumnoDetail
    },
    { 
        path: 'alumnos/editar/:id', 
        component: NewAlumno
    },
];
