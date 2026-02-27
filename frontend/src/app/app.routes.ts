import { Routes } from '@angular/router';
import { EmployeeList } from './components/employee-list/employee-list';

export const routes: Routes = [
    { path: '', redirectTo: 'employee', pathMatch: 'full' },
    { path: 'employee', component: EmployeeList },
];
