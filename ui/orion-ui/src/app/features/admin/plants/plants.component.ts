import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';

interface Plant {
  id: string;
  name: string;
  status: 'Active' | 'Inactive';
  modules: string[];
}

@Component({
  selector: 'app-plant-management',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './plants.component.html'
})
export class PlantManagementComponent {
  public plants = signal<Plant[]>([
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

  public toggleModule(plantId: string, moduleId: string) {
    this.plants.update(list => list.map(p => {
      if (p.id === plantId) {
        const hasModule = p.modules.includes(moduleId);
        const updatedModules = hasModule 
          ? p.modules.filter(m => m !== moduleId)
          : [...p.modules, moduleId];
        return { ...p, modules: updatedModules };
      }
      return p;
    }));
  }
}
