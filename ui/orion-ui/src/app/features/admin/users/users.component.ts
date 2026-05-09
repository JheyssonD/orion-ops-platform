import { Component, inject, OnInit, signal, OnDestroy, HostListener } from '@angular/core';
import { CommonModule, DOCUMENT } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

interface User {
  id: string;
  email: string;
  roleName: string;
  plantName: string;
  isActive: boolean;
}

interface Plant {
  id: string;
  name: string;
}

import { NotificationService } from '../../../core/services/notification.service';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss'
})
export class UserManagementComponent implements OnInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly fb = inject(FormBuilder);
  private readonly notificationService = inject(NotificationService);
  private readonly document = inject(DOCUMENT);

  public users = signal<User[]>([]);
  public plants = signal<Plant[]>([]);
  public isLoading = signal(false);
  public isSubmitting = signal(false);
  public isModalOpen = signal(false);

  public userForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    plantId: ['', [Validators.required]],
    roleId: ['', [Validators.required]]
  });

  public ngOnInit() {
    this.loadData();
  }

  private loadData() {
    this.isLoading.set(true);
    // Load Users
    this.http.get<User[]>('/api/users').subscribe({
      next: (data) => this.users.set(data),
      complete: () => this.isLoading.set(false)
    });

    // Load Plants for the selection modal
    this.http.get<Plant[]>('/api/admin/plants').subscribe({
      next: (data) => this.plants.set(data)
    });
  }

  public roles = [
    { id: '18536f94-118a-4467-856c-0e86b0f27914', name: 'Operator' },
    { id: '2c5a1f2e-6f8d-4b9a-9e1d-3f5c7a9b1d2e', name: 'PlantAdmin' },
    { id: '3d9b2e1f-8c7a-4d6b-9e1d-4a8c2b5d6e1f', name: 'Viewer' }
  ];

  @HostListener('document:keydown.escape', ['$event'])
  public onEscKeydown() {
    if (this.isModalOpen()) {
      this.closeCreateModal();
    }
  }

  public openCreateModal() {
    this.userForm.reset();
    this.isModalOpen.set(true);
    this.document.body.style.overflow = 'hidden';
    
    // Focus Trap initial focus (optional but good)
    setTimeout(() => {
      const firstInput = this.document.querySelector('input[formControlName="email"]') as HTMLElement;
      firstInput?.focus();
    }, 100);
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
    this.http.post('/api/users', this.userForm.value).subscribe({
      next: () => {
        this.loadData();
        this.notificationService.success('Usuario Creado', 'La identidad ha sido provisionada exitosamente.');
        this.closeCreateModal();
        this.isSubmitting.set(false);
      },
      error: () => {
        this.isSubmitting.set(false);
        // The interceptor will handle the visual Toast
      }
    });
  }
}
