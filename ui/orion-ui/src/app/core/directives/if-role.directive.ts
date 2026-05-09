import { Directive, Input, TemplateRef, ViewContainerRef, inject, effect, signal } from '@angular/core';
import { AuthService, UserRole } from '../services/auth.service';

@Directive({
  selector: '[ifRole]',
  standalone: true
})
export class IfRoleDirective {
  private authService = inject(AuthService);
  private templateRef = inject(TemplateRef<any>);
  private viewContainer = inject(ViewContainerRef);
  
  private roles = signal<UserRole[]>([]);

  @Input() set ifRole(roles: UserRole | UserRole[]) {
    this.roles.set(Array.isArray(roles) ? roles : [roles]);
  }

  constructor() {
    effect(() => {
      const allowedRoles = this.roles();
      const currentRole = this.authService.user()?.role;
      
      this.viewContainer.clear();
      if (currentRole && allowedRoles.includes(currentRole)) {
        this.viewContainer.createEmbeddedView(this.templateRef);
      }
    });
  }
}
