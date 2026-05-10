import { Routes } from '@angular/router';
import { ShellComponent } from './core/components/shell/shell.component';
import { DashboardComponent } from './features/oee-dashboard/dashboard.component';
import { OrdersComponent } from './features/orders/orders.component';
import { OrdersDashboardComponent } from './features/orders-dashboard/orders-dashboard.component';
import { HourlyProductionComponent } from './features/hourly-production/hourly-production.component';
import { GapDashboardComponent } from './features/gap-dashboard/gap-dashboard.component';
import { PlantManagementComponent } from './features/admin/plants/plants.component';
import { UserManagementComponent } from './features/admin/users/users.component';
import { ProductsComponent } from './features/catalogs/products/products.component';
import { RoutingsComponent } from './features/catalogs/routings/routings.component';
import { ProfileComponent } from './features/profile/profile.component';
import { LoginComponent } from './features/auth/login.component';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  {
    path: '',
    component: ShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'oee-dashboard', pathMatch: 'full' },
      { path: 'oee-dashboard', component: DashboardComponent },
      { path: 'orders', component: OrdersComponent },
      { path: 'orders-dashboard', component: OrdersDashboardComponent },
      { path: 'hourly-production', component: HourlyProductionComponent },
      { path: 'gap-dashboard', component: GapDashboardComponent },
      { path: 'profile', component: ProfileComponent },
      {
        path: 'admin/plants',
        component: PlantManagementComponent,
        canActivate: [roleGuard],
        data: { roles: ['SystemAdmin'] }
      },
      {
        path: 'admin/users',
        component: UserManagementComponent,
        canActivate: [roleGuard],
        data: { roles: ['SystemAdmin', 'PlantAdmin'] }
      },
      {
        path: 'admin/products',
        component: ProductsComponent,
        canActivate: [roleGuard],
        data: { roles: ['SystemAdmin', 'PlantAdmin'] }
      },
      {
        path: 'admin/work-centers',
        loadComponent: () => import('./features/catalogs/work-centers/work-centers.component').then(m => m.WorkCentersComponent),
        canActivate: [roleGuard],
        data: { roles: ['SystemAdmin', 'PlantAdmin'] }
      },
      {
        path: 'admin/machines',
        loadComponent: () => import('./features/catalogs/machines/machines.component').then(m => m.MachinesComponent),
        canActivate: [roleGuard],
        data: { roles: ['SystemAdmin', 'PlantAdmin'] }
      },
      {
        path: 'admin/routings',
        component: RoutingsComponent,
        canActivate: [roleGuard],
        data: { roles: ['SystemAdmin', 'PlantAdmin'] }
      }
    ]
  },
  { path: '**', redirectTo: '/login' }
];
