import { Component, inject, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { HttpClient } from '@angular/common/http';
import { NotificationService } from '../../core/services/notification.service';
import { firstValueFrom } from 'rxjs';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './profile.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './profile.component.scss',
})
export class ProfileComponent implements OnInit {
  public readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly http = inject(HttpClient);
  private readonly notifications = inject(NotificationService);

  public isSubmitting = signal(false);
  public isSuccess = signal(false);

  public passwordForm = this.fb.group(
    {
      currentPassword: ['', [Validators.required, Validators.minLength(6)]],
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]],
    },
    { validators: this.passwordMatchValidator },
  );

  private passwordMatchValidator(group: AbstractControl): ValidationErrors | null {
    const newPass = group.get('newPassword')?.value;
    const confirm = group.get('confirmPassword')?.value;
    return newPass === confirm ? null : { passwordMismatch: true };
  }

  public ngOnInit() {}

  public async submitPasswordChange() {
    if (this.passwordForm.invalid || this.isSubmitting()) return;

    this.isSubmitting.set(true);
    try {
      await firstValueFrom(
        this.http.put('/api/profile/password', {
          currentPassword: this.passwordForm.value.currentPassword,
          newPassword: this.passwordForm.value.newPassword,
        }),
      );
      this.notifications.success(
        'Credenciales Actualizadas',
        'Tu contraseña ha sido cambiada exitosamente.',
      );
      this.isSuccess.set(true);
      this.passwordForm.reset();
    } catch {
      this.notifications.error('Error', 'La contraseña actual no es correcta.');
    } finally {
      this.isSubmitting.set(false);
    }
  }

  public get roleLabel(): string {
    const roleMap: Record<string, string> = {
      SystemAdmin: 'Administrador de Sistema',
      PlantAdmin: 'Administrador de Planta',
      Operator: 'Operador',
      Viewer: 'Observador',
    };
    return roleMap[this.auth.user()?.role ?? ''] ?? 'Sin rol';
  }
}
