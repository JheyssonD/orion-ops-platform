import { Routes } from '@angular/router';
import { DashboardComponent } from './features/oee-dashboard/dashboard.component';

export const routes: Routes = [
  { path: '', redirectTo: 'oee-dashboard', pathMatch: 'full' },
  { path: 'oee-dashboard', component: DashboardComponent }
];
