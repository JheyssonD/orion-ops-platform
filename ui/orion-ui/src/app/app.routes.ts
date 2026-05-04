import { Routes } from '@angular/router';
import { ShellComponent } from './core/components/shell/shell.component';
import { DashboardComponent } from './features/oee-dashboard/dashboard.component';
import { OrdersComponent } from './features/orders/orders.component';
import { OrdersDashboardComponent } from './features/orders-dashboard/orders-dashboard.component';
import { HourlyProductionComponent } from './features/hourly-production/hourly-production.component';
import { GapDashboardComponent } from './features/gap-dashboard/gap-dashboard.component';
import { TenantManagementComponent } from './features/admin/tenants/tenants.component';
import { UserManagementComponent } from './features/admin/users/users.component';

export const routes: Routes = [
  {
    path: '',
    component: ShellComponent,
    children: [
      { path: '', redirectTo: 'oee-dashboard', pathMatch: 'full' },
      { path: 'oee-dashboard', component: DashboardComponent },
      { path: 'orders', component: OrdersComponent },
      { path: 'orders-dashboard', component: OrdersDashboardComponent },
      { path: 'hourly-production', component: HourlyProductionComponent },
      { path: 'gap-dashboard', component: GapDashboardComponent },
      { path: 'admin/tenants', component: TenantManagementComponent },
      { path: 'admin/users', component: UserManagementComponent }
    ]
  }
];
