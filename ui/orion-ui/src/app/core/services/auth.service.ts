import { Injectable, signal, computed, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { Router } from '@angular/router';

export type UserRole = 'SystemAdmin' | 'PlantAdmin' | 'Operator' | 'Viewer';

export interface UserContext {
  id: string;
  name: string;
  role: UserRole;
  plantId: string | null;
  enabledFeatures: string[];
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  // Estado reactivo del usuario
  private userContext = signal<UserContext | null>(null);
  private token = signal<string | null>(localStorage.getItem('orion_token'));

  constructor() {
    // Intentar restaurar sesión si hay token
    const savedUser = localStorage.getItem('orion_user');
    if (savedUser && this.token()) {
      this.userContext.set(JSON.parse(savedUser));
    }
  }

  public readonly user = this.userContext.asReadonly();

  // Selectores computados
  public readonly isAuthenticated = computed(() => !!this.userContext());
  public readonly isSystemAdmin = computed(() => this.userContext()?.role === 'SystemAdmin');
  public readonly isPlantAdmin = computed(() => this.userContext()?.role === 'PlantAdmin');
  public readonly isAdmin = computed(() => this.isSystemAdmin() || this.isPlantAdmin());
  public readonly currentPlantId = computed(() => this.userContext()?.plantId);

  public async login(credentials: { email: string, password: string }): Promise<void> {
    try {
      const response = await firstValueFrom(
        this.http.post<{ token: string }>('/api/auth/login', credentials)
      );

      this.token.set(response.token);
      localStorage.setItem('orion_token', response.token);

      // Decodificar token para obtener contexto (Simulado por ahora, o llamar a /api/profile)
      // Para Phase 1, vamos a llamar a /api/profile para obtener el contexto real
      const userContext = await firstValueFrom(
        this.http.get<UserContext>('/api/profile', {
          headers: { Authorization: `Bearer ${response.token}` }
        })
      );

      this.userContext.set(userContext);
      localStorage.setItem('orion_user', JSON.stringify(userContext));
      
      this.router.navigate(['/']);
    } catch (error) {
      console.error('Login failed', error);
      throw error;
    }
  }

  public logout() {
    this.userContext.set(null);
    this.token.set(null);
    localStorage.removeItem('orion_token');
    localStorage.removeItem('orion_user');
    this.router.navigate(['/login']);
  }

  public getToken(): string | null {
    return this.token();
  }

  public hasPermission(roleRequired: UserRole): boolean {
    const currentRole = this.userContext()?.role;
    if (!currentRole) return false;

    const rolesHierarchy: Record<UserRole, number> = {
      'SystemAdmin': 4,
      'PlantAdmin': 3,
      'Operator': 2,
      'Viewer': 1
    };

    return rolesHierarchy[currentRole] >= rolesHierarchy[roleRequired];
  }

  /** @internal solo para pruebas unitarias */
  public setUserContextForTest(context: UserContext | null) {
    this.userContext.set(context);
  }
}
