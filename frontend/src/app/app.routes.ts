import { Routes } from '@angular/router';
import { AlumnoDetail } from './components/alumno/alumno-detail/alumno-detail';

export const routes: Routes = [
    {path: 'alumnos/:id', component: AlumnoDetail}
];
