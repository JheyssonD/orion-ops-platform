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
    const user = this.authService.user();
    if (!user) return [];

    const items = [
      { id: 'oee-dashboard', path: '/oee-dashboard', label: 'OEE Dashboard', icon: '📊', roles: ['SystemAdmin', 'TenantAdmin', 'Operator', 'Viewer'] },
      { id: 'orders', path: '/orders', label: 'Gestión de Órdenes', icon: '📝', roles: ['SystemAdmin', 'TenantAdmin', 'Operator'] },
      { id: 'orders-dashboard', path: '/orders-dashboard', label: 'Dashboard Órdenes', icon: '📈', roles: ['SystemAdmin', 'TenantAdmin', 'Viewer'] },
      { id: 'hourly-production', path: '/hourly-production', label: 'Producción x Hora', icon: '🕒', roles: ['SystemAdmin', 'TenantAdmin', 'Operator', 'Viewer'] },
      { id: 'gap-dashboard', path: '/gap-dashboard', label: 'Análisis de Gaps', icon: '📉', roles: ['SystemAdmin', 'TenantAdmin', 'Viewer'] },
      { id: 'admin-tenants', path: '/admin/tenants', label: 'Gestión de Tenants', icon: '🏢', roles: ['SystemAdmin'], skipFeatureCheck: true },
      { id: 'admin-users', path: '/admin/users', label: 'Gestión de Usuarios', icon: '👥', roles: ['TenantAdmin'], skipFeatureCheck: true }
    ];

    return items.filter(item => {
      const hasRole = item.roles.includes(user.role);
      const isEnabled = item.skipFeatureCheck || user.enabledFeatures.includes(item.id);
      return hasRole && isEnabled;
    });
  });
}
