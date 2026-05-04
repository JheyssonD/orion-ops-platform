import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';

interface Tenant {
  id: string;
  name: string;
  status: 'Active' | 'Inactive';
  modules: string[];
}

@Component({
  selector: 'app-tenant-management',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tenants.component.html'
})
export class TenantManagementComponent {
  public tenants = signal<Tenant[]>([
    { id: '1', name: 'Planta Monterrey', status: 'Active', modules: ['oee-dashboard', 'orders'] },
    { id: '2', name: 'Planta Queretaro', status: 'Active', modules: ['oee-dashboard', 'orders', 'gap-dashboard'] },
    { id: '3', name: 'Planta Toluca', status: 'Inactive', modules: ['oee-dashboard'] }
  ]);

  public availableModules = [
    { id: 'oee-dashboard', label: 'OEE Dashboard' },
    { id: 'orders', label: 'Gestión de Órdenes' },
    { id: 'orders-dashboard', label: 'Dashboard Órdenes' },
    { id: 'hourly-production', label: 'Producción x Hora' },
    { id: 'gap-dashboard', label: 'Análisis de Gaps' }
  ];

  public toggleModule(tenantId: string, moduleId: string) {
    this.tenants.update(list => list.map(t => {
      if (t.id === tenantId) {
        const hasModule = t.modules.includes(moduleId);
        const updatedModules = hasModule 
          ? t.modules.filter(m => m !== moduleId)
          : [...t.modules, moduleId];
        return { ...t, modules: updatedModules };
      }
      return t;
    }));
  }
}
