import {
  Component,
  inject,
  OnInit,
  signal,
  OnDestroy,
  HostListener,
  ChangeDetectionStrategy,
} from '@angular/core';
import { CommonModule, DOCUMENT } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { UserService } from '../../../core/services/user.service';
import { PlantService } from '../../../core/services/plant.service';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { User, CreateUserRequest, UserRole } from '../../../core/models/user.model';
import { Plant } from '../../../core/models/plant.model';
import { HasRoleDirective } from '../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HasRoleDirective],
  templateUrl: './users.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './users.component.scss',
})
export class UserManagementComponent implements OnInit, OnDestroy {
  private readonly userService = inject(UserService);
  private readonly plantService = inject(PlantService);
  private readonly authService = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly notificationService = inject(NotificationService);
  private readonly document = inject(DOCUMENT);

  public users = signal<User[]>([]);
  public plants = signal<Plant[]>([]);
  public isLoading = signal(false);
  public isSubmitting = signal(false);
  public isModalOpen = signal(false);

  public roles: { id: UserRole; name: string }[] = [
    { id: 'SystemAdmin', name: 'Administrador de Sistema' },
    { id: 'PlantAdmin', name: 'Administrador de Planta' },
    { id: 'Operator', name: 'Operador de Planta' },
    { id: 'Viewer', name: 'Observador' },
  ];

  public userForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    name: ['', [Validators.required, Validators.minLength(3)]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    plantId: [null as string | null],
    role: ['Operator' as UserRole, [Validators.required]],
  });

  public ngOnInit() {
    this.loadData();
  }

  private loadData() {
    this.isLoading.set(true);

    // Load Users
    this.userService.getUsers().subscribe({
      next: (data) => this.users.set(data),
      complete: () => this.isLoading.set(false),
    });

    // Load Plants for the selection modal
    this.plantService.getPlants().subscribe({
      next: (data) => this.plants.set(data),
    });
  }

  @HostListener('document:keydown.escape')
  public onEscKeydown() {
    if (this.isModalOpen()) {
      this.closeCreateModal();
    }
  }

  public openCreateModal() {
    this.userForm.reset({ role: 'Operator', plantId: null });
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

  public submitCreate() {
    if (this.userForm.invalid || this.isSubmitting()) return;

    this.isSubmitting.set(true);
    const request: CreateUserRequest = {
      email: this.userForm.value.email!,
      name: this.userForm.value.name!,
      password: this.userForm.value.password!,
      role: this.userForm.value.role!,
      plantId: this.userForm.value.plantId || null,
    };

    this.userService.createUser(request).subscribe({
      next: () => {
        this.loadData();
        this.notificationService.success(
          'Usuario Creado',
          'La identidad ha sido provisionada exitosamente.',
        );
        this.closeCreateModal();
        this.isSubmitting.set(false);
      },
      error: () => {
        this.isSubmitting.set(false);
      },
    });
  }

  public toggleStatus(user: User) {
    this.userService.toggleUserStatus(user.id, !user.isActive).subscribe({
      next: () => {
        this.loadData();
        this.notificationService.success(
          'Estado Actualizado',
          `El usuario ha sido ${!user.isActive ? 'activado' : 'desactivado'}.`,
        );
      },
    });
  }
}
