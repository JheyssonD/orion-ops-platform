export type UserRole = 'SystemAdmin' | 'PlantAdmin' | 'Operator' | 'Viewer';

export interface User {
  id: string;
  email: string;
  name: string;
  role: UserRole;
  plantId: string | null;
  isActive: boolean;
  createdAt: Date;
}

export interface CreateUserRequest {
  email: string;
  name: string;
  role: UserRole;
  plantId: string | null;
  password?: string;
}

export interface UpdateUserRoleRequest {
  userId: string;
  newRole: UserRole;
}
