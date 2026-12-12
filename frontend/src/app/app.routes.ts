import { Routes } from '@angular/router';
import { AlumnoDetail } from './components/alumno/alumno-detail/alumno-detail';
import { AlumnoTabla } from './components/alumno/alumno-tabla/alumno-tabla';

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
        path: 'alumnos/:id', 
        component: AlumnoDetail
    }
];
