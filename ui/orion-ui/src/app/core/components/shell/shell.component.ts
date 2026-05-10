import { Component, inject, computed, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { DOCUMENT } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { ThemeService } from '../../services/theme.service';
import { ToastComponent } from '../toast/toast.component';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive, ToastComponent],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ShellComponent {
  private authService = inject(AuthService);
  private themeService = inject(ThemeService);
  private router = inject(Router);
  private document = inject(DOCUMENT);

  public user = this.authService.user;
  public isSidebarOpen = signal(false);
  public currentTheme = this.themeService.currentTheme;

  public toggleSidebar() {
    this.isSidebarOpen.update(v => !v);
    // Block scroll when sidebar is open on mobile
    if (this.isSidebarOpen()) {
      this.document.body.style.overflow = 'hidden';
    } else {
      this.document.body.style.overflow = 'auto';
    }
  }

  public toggleTheme() {
    this.themeService.toggleTheme();
  }

  constructor() {
    // AuthGuard en app.routes.ts maneja la redirección — no necesitamos lógica manual aquí.
  }

  public logout() {
    this.authService.logout();
  }

  public currentSectionLabel = computed(() => {
    const url = this.router.url;
    const items = this.menuItems();
    const activeItem = items.find(item => url.startsWith(item.path));
    return activeItem ? activeItem.label : 'Dashboard';
  });

  public menuItems = computed(() => {
    const user = this.authService.user();
    if (!user) return [];

    const items = [
      { id: 'oee-dashboard', path: '/oee-dashboard', label: 'Dashboard OEE', icon: '📊', roles: ['PlantAdmin', 'Operator', 'Viewer'] },
      { id: 'admin-products', path: '/admin/products', label: 'Gestión de Productos', icon: '📦', roles: ['PlantAdmin'], skipFeatureCheck: true },
      { id: 'admin-workcenters', path: '/admin/workcenters', label: 'Gestión de Centros de Trabajo', icon: '🛠️', roles: ['PlantAdmin'], skipFeatureCheck: true },
      { id: 'admin-machines', path: '/admin/machines', label: 'Gestión de Máquinas', icon: '🏭', roles: ['PlantAdmin'], skipFeatureCheck: true },
      { id: 'admin-routings', path: '/admin/routings', label: 'Hojas de Ruta', icon: '🗺️', roles: ['PlantAdmin'], skipFeatureCheck: true },
      { id: 'orders', path: '/orders', label: 'Gestión de Órdenes', icon: '📝', roles: ['PlantAdmin', 'Operator'] },
      { id: 'hourly-production', path: '/hourly-production', label: 'Producción x Hora', icon: '🕒', roles: ['PlantAdmin', 'Operator', 'Viewer'] },
      { id: 'orders-dashboard', path: '/orders-dashboard', label: 'Dashboard Órdenes', icon: '📈', roles: ['PlantAdmin', 'Viewer'] },
      { id: 'gap-dashboard', path: '/gap-dashboard', label: 'Análisis de Gaps', icon: '📉', roles: ['PlantAdmin', 'Viewer'] },
      { id: 'admin-users', path: '/admin/users', label: 'Gestión de Usuarios', icon: '👥', roles: ['PlantAdmin'], skipFeatureCheck: true },
      { id: 'admin-plants', path: '/admin/plants', label: 'Gestión de Plantas', icon: '🏢', roles: ['SystemAdmin'], skipFeatureCheck: true },
      { id: 'profile', path: '/profile', label: 'Mi Perfil', icon: '⚙️', roles: ['SystemAdmin', 'PlantAdmin', 'Operator', 'Viewer'], skipFeatureCheck: true }
    ];

    return items.filter(item => {
      const hasRole = item.roles.includes(user.role);
      const isEnabled = item.skipFeatureCheck || user.enabledFeatures.includes(item.id);
      return hasRole && isEnabled;
    });
  });
}
