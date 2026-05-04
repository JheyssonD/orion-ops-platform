import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';

interface User {
  id: string;
  name: string;
  role: string;
  lastLogin: string;
}

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './users.component.html'
})
export class UserManagementComponent {
  public users = signal<User[]>([
    { id: '1', name: 'Juan Pérez', role: 'Operator', lastLogin: '2026-05-04 10:30' },
    { id: '2', name: 'María García', role: 'TenantAdmin', lastLogin: '2026-05-04 09:15' },
    { id: '3', name: 'Carlos Ruiz', role: 'Viewer', lastLogin: '2026-05-03 16:45' }
  ]);
}
