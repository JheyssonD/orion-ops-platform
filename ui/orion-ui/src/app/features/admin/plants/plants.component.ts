import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';

interface Plant {
  id: string;
  name: string;
  identifier: string;
  isActive: boolean;
  features: string[];
}

@Component({
  selector: 'app-plant-management',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './plants.component.html'
})
export class PlantManagementComponent implements OnInit {
  private readonly http = inject(HttpClient);
  public readonly auth = inject(AuthService);

  public plants = signal<Plant[]>([]);
  public isLoading = signal(false);

  public ngOnInit() {
    this.loadPlants();
  }

  public loadPlants() {
    this.isLoading.set(true);
    this.http.get<Plant[]>('/api/admin/plants').subscribe({
      next: (data) => {
        this.plants.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  public availableModules = [
    { id: 'oee-dashboard', label: 'OEE Dashboard' },
    { id: 'orders', label: 'Gestión de Órdenes' },
    { id: 'orders-dashboard', label: 'Dashboard Órdenes' },
    { id: 'hourly-production', label: 'Producción x Hora' },
    { id: 'gap-dashboard', label: 'Análisis de Gaps' }
  ];

  public createPlant() {
    // Provisoriamente mostraremos un prompt o navegaremos a un form
    console.log('Abriendo creación de planta...');
  }

  public toggleModule(plantId: string, moduleId: string) {
    // TODO: Implementar persistencia vía Command
  }
}
