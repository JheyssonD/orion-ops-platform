import { Component, OnInit, inject, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CatalogService, WorkCenter } from '../../../core/services/catalog.service';
import { NotificationService } from '../../../core/services/notification.service';
import { ThemeService } from '../../../core/services/theme.service';

@Component({
  selector: 'app-work-centers',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './work-centers.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrls: ['./work-centers.component.css'],
})
export class WorkCentersComponent implements OnInit {
  private fb = inject(FormBuilder);
  private catalogService = inject(CatalogService);
  private notificationService = inject(NotificationService);
  public themeService = inject(ThemeService);

  public workCenters = signal<WorkCenter[]>([]);
  public isLoading = signal(false);
  public isModalOpen = signal(false);
  public isSubmitting = signal(false);

  public workCenterForm: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    description: [''],
  });

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.isLoading.set(true);
    this.catalogService.getWorkCenters().subscribe({
      next: (data) => this.workCenters.set(data),
      error: () =>
        this.notificationService.error(
          'Error',
          'No se pudo cargar el catálogo de centros de trabajo',
        ),
      complete: () => this.isLoading.set(false),
    });
  }

  openCreateModal() {
    this.workCenterForm.reset();
    this.isModalOpen.set(true);
  }

  closeCreateModal() {
    this.isModalOpen.set(false);
  }

  submitCreate() {
    if (this.workCenterForm.invalid) return;

    this.isSubmitting.set(true);
    this.catalogService.createWorkCenter(this.workCenterForm.value).subscribe({
      next: () => {
        this.notificationService.success('Éxito', 'Centro de trabajo registrado correctamente');
        this.closeCreateModal();
        this.loadData();
      },
      error: (err) => {
        this.notificationService.error(
          'Error',
          err.error?.detail || 'No se pudo registrar el centro de trabajo',
        );
      },
      complete: () => this.isSubmitting.set(false),
    });
  }
}
