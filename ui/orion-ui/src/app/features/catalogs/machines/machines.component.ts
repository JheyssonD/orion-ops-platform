import { Component, OnInit, inject, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CatalogService, Machine, WorkCenter } from '../../../core/services/catalog.service';
import { NotificationService } from '../../../core/services/notification.service';
import { ThemeService } from '../../../core/services/theme.service';

@Component({
  selector: 'app-machines',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './machines.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrls: ['./machines.component.css'],
})
export class MachinesComponent implements OnInit {
  private fb = inject(FormBuilder);
  private catalogService = inject(CatalogService);
  private notificationService = inject(NotificationService);
  public themeService = inject(ThemeService);

  public machines = signal<Machine[]>([]);
  public workCenters = signal<WorkCenter[]>([]);
  public isLoading = signal(false);
  public isModalOpen = signal(false);
  public isSubmitting = signal(false);

  public machineForm: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    code: ['', [Validators.required, Validators.minLength(2)]],
    workCenterId: ['', [Validators.required]],
  });

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.isLoading.set(true);
    this.catalogService.getMachines().subscribe({
      next: (data) => this.machines.set(data),
      error: () =>
        this.notificationService.error('Error', 'No se pudo cargar el catálogo de máquinas'),
      complete: () => this.isLoading.set(false),
    });

    this.catalogService.getWorkCenters().subscribe({
      next: (data) => this.workCenters.set(data),
      error: () =>
        this.notificationService.error('Error', 'No se pudo cargar los centros de trabajo'),
    });
  }

  openCreateModal() {
    this.machineForm.reset();
    this.isModalOpen.set(true);
  }

  closeCreateModal() {
    this.isModalOpen.set(false);
  }

  submitCreate() {
    if (this.machineForm.invalid) return;

    this.isSubmitting.set(true);
    this.catalogService.createMachine(this.machineForm.value).subscribe({
      next: () => {
        this.notificationService.success('Éxito', 'Máquina registrada correctamente');
        this.closeCreateModal();
        this.loadData();
      },
      error: (err) => {
        this.notificationService.error(
          'Error',
          err.error?.detail || 'No se pudo registrar la máquina',
        );
      },
      complete: () => this.isSubmitting.set(false),
    });
  }
}
