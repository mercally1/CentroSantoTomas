import { Routes } from '@angular/router';
import { AlumnoDetail } from './components/alumno/alumno-detail/alumno-detail';
import { AlumnoTabla } from './components/alumno/alumno-tabla/alumno-tabla';
import { NewAlumno } from './components/alumno/new-alumno/new-alumno';
import { MaestroTable } from './components/maestro/maestro-table/maestro-table';
import { NewMaestro } from './components/maestro/new-maestro/new-maestro';

export const routes: Routes = [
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

    //links: Mestros
    {
        path: 'maestros', 
        component: MaestroTable
    },
    { 
        path: 'maestros/nuevo',
        component: NewMaestro   
    },
    {   path: 'maestros/editar/:id', 
        component: NewMaestro 
    },
];
