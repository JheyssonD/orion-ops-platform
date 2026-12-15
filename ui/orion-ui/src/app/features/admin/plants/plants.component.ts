import {
  Component,
  inject,
  OnInit,
  signal,
  OnDestroy,
  ChangeDetectionStrategy,
} from '@angular/core';
import { CommonModule, DOCUMENT } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { ThemeService } from '../../../core/services/theme.service';
import { PlantService } from '../../../core/services/plant.service';
import { Plant } from '../../../core/models/plant.model';
import { NotificationService } from '../../../core/services/notification.service';
import { HasRoleDirective } from '../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-plant-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HasRoleDirective],
  templateUrl: './plants.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './plants.component.scss',
})
export class PlantManagementComponent implements OnInit, OnDestroy {
  private readonly plantService = inject(PlantService);
  private readonly fb = inject(FormBuilder);
  public readonly auth = inject(AuthService);
  public readonly themeService = inject(ThemeService);
  private readonly notificationService = inject(NotificationService);
  private readonly document = inject(DOCUMENT);

  public plants = signal<Plant[]>([]);
  public isLoading = signal(false);
  public isSubmitting = signal(false);
  public isModalOpen = signal(false);
  public createdPlantCredentials = signal<{
    email: string;
    pass: string;
    plantName: string;
  } | null>(null);

  public plantForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    identifier: ['', [Validators.required, Validators.pattern(/^[a-z0-9-]+$/)]],
    initialFeatures: [[] as string[]],
  });

  public ngOnInit() {
    this.loadPlants();
  }

  public loadPlants() {
    this.isLoading.set(true);
    this.plantService.getPlants().subscribe({
      next: (data) => {
        this.plants.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  public availableModules = [
    { id: 'oee-dashboard', label: 'OEE Dashboard' },
    { id: 'orders', label: 'Gestión de Órdenes' },
    { id: 'orders-dashboard', label: 'Dashboard Órdenes' },
    { id: 'hourly-production', label: 'Producción x Hora' },
    { id: 'gap-dashboard', label: 'Análisis de Gaps' },
  ];

  public openCreateModal() {
    this.plantForm.reset({ initialFeatures: [] });
    this.isModalOpen.set(true);
    this.document.body.style.overflow = 'hidden';
  }

  public closeCreateModal() {
    this.isModalOpen.set(false);
    this.document.body.style.overflow = 'auto';
  }

  public ngOnDestroy() {
    this.document.body.style.overflow = 'auto';
  }

  public toggleFeatureInForm(featureId: string) {
    const current = this.plantForm.value.initialFeatures || [];
    const updated = current.includes(featureId)
      ? current.filter((id) => id !== featureId)
      : [...current, featureId];
    this.plantForm.patchValue({ initialFeatures: updated });
  }

  public submitCreate() {
    if (this.plantForm.invalid || this.isSubmitting()) return;

    this.isSubmitting.set(true);
    const request = {
      name: this.plantForm.value.name!,
      identifier: this.plantForm.value.identifier!,
      features: this.plantForm.value.initialFeatures || [],
    };

    this.plantService.createPlant(request).subscribe({
      next: (response) => {
        this.loadPlants();
        this.notificationService.success(
          'Planta Creada',
          'La nueva unidad operativa ha sido registrada.',
        );

        // Simular o capturar credenciales auto-generadas
        this.createdPlantCredentials.set({
          plantName: request.name,
          email: `admin@${request.identifier}.orion.com`,
          pass: 'Orion2024!', // Password estándar inicial
        });

        this.closeCreateModal();
        this.isSubmitting.set(false);
      },
      error: () => {
        this.isSubmitting.set(false);
      },
    });
  }

  public toggleModule(plantId: string, moduleId: string) {
    const plant = this.plants().find((p) => p.id === plantId);
    if (!plant) return;

    const currentFeatures = plant.features ? [...plant.features] : [];
    const updatedFeatures = currentFeatures.includes(moduleId)
      ? currentFeatures.filter((f) => f !== moduleId)
      : [...currentFeatures, moduleId];

    // Optimistic Update
    const updatedPlants = this.plants().map((p) =>
      p.id === plantId ? { ...p, features: updatedFeatures } : p,
    );
    this.plants.set(updatedPlants);

    // Persist
    this.plantService
      .updatePlant(plantId, {
        name: plant.name,
        isActive: plant.isActive,
        features: updatedFeatures,
      })
      .subscribe({
        next: () => {
          this.notificationService.success(
            'Módulos Actualizados',
            'Las capacidades de la planta han sido modificadas.',
          );
        },
        error: () => {
          this.loadPlants(); // Rollback
        },
      });
  }
}
