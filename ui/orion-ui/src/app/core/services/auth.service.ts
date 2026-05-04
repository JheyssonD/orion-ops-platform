import { Injectable, signal, computed } from '@angular/core';

export type UserRole = 'SystemAdmin' | 'TenantAdmin' | 'Operator' | 'Viewer';

export interface UserContext {
  id: string;
  name: string;
  role: UserRole;
  tenantId?: string;
  enabledFeatures: string[]; // Lista de módulos activos para este tenant
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // Estado reactivo del usuario
  private userContext = signal<UserContext | null>({
    id: '1',
    name: 'Admin Orion',
    role: 'SystemAdmin', // Valor inicial para pruebas
    tenantId: '00000000-0000-0000-0000-000000000000',
    enabledFeatures: ['oee-dashboard', 'orders', 'orders-dashboard', 'hourly-production', 'gap-dashboard']
  });

  public readonly user = this.userContext.asReadonly();

  // Selectores computados
  public readonly isAuthenticated = computed(() => !!this.userContext());
  public readonly isSystemAdmin = computed(() => this.userContext()?.role === 'SystemAdmin');
  public readonly isTenantAdmin = computed(() => this.userContext()?.role === 'TenantAdmin');
  public readonly currentTenantId = computed(() => this.userContext()?.tenantId);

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
      'TenantAdmin': 3,
      'Operator': 2,
      'Viewer': 1
    };

    return rolesHierarchy[currentRole] >= rolesHierarchy[roleRequired];
  }
}
