import { Injectable, signal, computed } from '@angular/core';

export type UserRole = 'SystemAdmin' | 'PlantAdmin' | 'Operator' | 'Viewer';

export interface UserContext {
  id: string;
  name: string;
  role: UserRole;
  plantId?: string;
  enabledFeatures: string[]; // Lista de módulos activos para esta Planta
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // Estado reactivo del usuario
  private userContext = signal<UserContext | null>({
    id: '1',
    name: 'Admin Orion',
    role: 'SystemAdmin', 
    plantId: '00000000-0000-0000-0000-000000000000',
    enabledFeatures: ['oee-dashboard', 'orders', 'orders-dashboard', 'hourly-production', 'gap-dashboard']
  });

  public readonly user = this.userContext.asReadonly();

  // Selectores computados
  public readonly isAuthenticated = computed(() => !!this.userContext());
  public readonly isSystemAdmin = computed(() => this.userContext()?.role === 'SystemAdmin');
  public readonly isPlantAdmin = computed(() => this.userContext()?.role === 'PlantAdmin');
  public readonly currentPlantId = computed(() => this.userContext()?.plantId);

  public login(user: UserContext) {
    this.userContext.set(user);
  }

  public logout() {
    this.userContext.set(null);
  }

  // Helper para verificar permisos granulares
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
}
