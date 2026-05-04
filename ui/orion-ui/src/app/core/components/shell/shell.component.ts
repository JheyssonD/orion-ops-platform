import { Component, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.css'
})
export class ShellComponent {
  private authService = inject(AuthService);

  public menuItems = computed(() => {
    const role = this.authService.user()?.role;
    
    const items = [
      { path: '/oee-dashboard', label: 'OEE Dashboard', icon: '📊', roles: ['SystemAdmin', 'TenantAdmin', 'Operator', 'Viewer'] },
      { path: '/orders', label: 'Gestión de Órdenes', icon: '📝', roles: ['SystemAdmin', 'TenantAdmin', 'Operator'] },
      { path: '/orders-dashboard', label: 'Dashboard Órdenes', icon: '📈', roles: ['SystemAdmin', 'TenantAdmin', 'Viewer'] },
      { path: '/hourly-production', label: 'Producción x Hora', icon: '🕒', roles: ['SystemAdmin', 'TenantAdmin', 'Operator', 'Viewer'] },
      { path: '/gap-dashboard', label: 'Análisis de Gaps', icon: '📉', roles: ['SystemAdmin', 'TenantAdmin', 'Viewer'] },
      { path: '/admin/tenants', label: 'Gestión de Tenants', icon: '🏢', roles: ['SystemAdmin'] },
      { path: '/admin/users', label: 'Gestión de Usuarios', icon: '👥', roles: ['TenantAdmin'] }
    ];

    return items.filter(item => role && item.roles.includes(role));
  });
}
