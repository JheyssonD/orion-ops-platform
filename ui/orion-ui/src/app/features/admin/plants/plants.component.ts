import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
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
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './plants.component.html',
  styleUrl: './plants.component.scss'
})
export class PlantManagementComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly fb = inject(FormBuilder);
  public readonly auth = inject(AuthService);

  public plants = signal<Plant[]>([]);
  public isLoading = signal(false);
  public isModalOpen = signal(false);

  public plantForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    identifier: ['', [Validators.required, Validators.pattern(/^[a-z0-9-]+$/)]],
    initialFeatures: [[] as string[]]
  });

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

  public openCreateModal() {
    this.plantForm.reset({ initialFeatures: [] });
    this.isModalOpen.set(true);
  }

  public closeCreateModal() {
    this.isModalOpen.set(false);
  }

  public toggleFeatureInForm(featureId: string) {
    const current = this.plantForm.value.initialFeatures || [];
    const updated = current.includes(featureId)
      ? current.filter(id => id !== featureId)
      : [...current, featureId];
    this.plantForm.patchValue({ initialFeatures: updated });
  }

  public submitCreate() {
    if (this.plantForm.invalid) return;

    this.isLoading.set(true);
    this.http.post('/api/admin/plants', this.plantForm.value).subscribe({
      next: () => {
        this.loadPlants();
        this.closeCreateModal();
      },
      error: (err) => {
        this.isLoading.set(false);
        alert('Error al crear planta: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public toggleModule(plantId: string, moduleId: string) {
    const plant = this.plants().find(p => p.id === plantId);
    if (!plant) return;

    const currentFeatures = [...plant.features];
    const updatedFeatures = currentFeatures.includes(moduleId)
      ? currentFeatures.filter(f => f !== moduleId)
      : [...currentFeatures, moduleId];

    // Optimistic Update
    const updatedPlants = this.plants().map(p => 
      p.id === plantId ? { ...p, features: updatedFeatures } : p
    );
    this.plants.set(updatedPlants);

    // Persist
    this.http.patch(`/api/admin/plants/${plantId}/features`, updatedFeatures).subscribe({
      error: (err) => {
        // Rollback on error
        this.loadPlants();
        alert('Error al actualizar módulos: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }
}
