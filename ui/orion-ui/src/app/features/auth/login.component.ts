import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="login-container">
      <div class="login-card">
        <h1>ORION PLATFORM</h1>
        <p>Industrial Management System</p>
        
        <form (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label for="email">Email</label>
            <input type="email" id="email" [(ngModel)]="email" name="email" required>
          </div>
          
          <div class="form-group">
            <label for="password">Password</label>
            <input type="password" id="password" [(ngModel)]="password" name="password" required>
          </div>
          
          @if (error()) {
            <div class="error-message">{{ error() }}</div>
          }
          
          <button type="submit" [disabled]="loading()">
            {{ loading() ? 'AUTHENTICATING...' : 'LOGIN' }}
          </button>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .login-container {
      height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      background: #f4f7f6;
    }
    .login-card {
      background: white;
      padding: 2.5rem;
      border-radius: 8px;
      box-shadow: 0 4px 20px rgba(0,0,0,0.1);
      width: 100%;
      max-width: 400px;
      text-align: center;
    }
    h1 { color: #D93600; margin-bottom: 0.5rem; }
    p { color: #666; margin-bottom: 2rem; }
    .form-group { text-align: left; margin-bottom: 1.5rem; }
    label { display: block; margin-bottom: 0.5rem; color: #333; font-weight: 500; }
    input { width: 100%; padding: 0.8rem; border: 1px solid #ddd; border-radius: 4px; }
    button { 
      width: 100%; padding: 1rem; background: #D93600; color: white; 
      border: none; border-radius: 4px; font-weight: bold; cursor: pointer;
    }
    button:disabled { background: #ccc; }
    .error-message { color: #d32f2f; margin-bottom: 1rem; font-size: 0.9rem; }
  `]
})
export class LoginComponent {
  private authService = inject(AuthService);
  
  email = '';
  password = '';
  loading = signal(false);
  error = signal<string | null>(null);

  async onSubmit() {
    this.loading.set(true);
    this.error.set(null);
    try {
      await this.authService.login({ email: this.email, password: this.password });
    } catch (err: any) {
      this.error.set('Authentication failed. Please check your credentials.');
    } finally {
      this.loading.set(false);
    }
  }
}
