import { Directive, Input, TemplateRef, ViewContainerRef, inject, effect } from '@angular/core';
import { AuthService, UserRole } from '../../core/services/auth.service';

@Directive({
  selector: '[appHasRole]',
  standalone: true
})
export class HasRoleDirective {
  private authService = inject(AuthService);
  private templateRef = inject(TemplateRef<any>);
  private viewContainer = inject(ViewContainerRef);

  private allowedRoles: UserRole[] = [];

  @Input() set appHasRole(roles: UserRole[]) {
    this.allowedRoles = roles;
    this.updateView();
  }

  constructor() {
    // Reaccionar a cambios en el contexto de usuario
    effect(() => {
      this.authService.user();
      this.updateView();
    });
  }

  private updateView() {
    const user = this.authService.user();
    const hasRole = user && this.allowedRoles.includes(user.role);

    this.viewContainer.clear();
    if (hasRole) {
      this.viewContainer.createEmbeddedView(this.templateRef);
    }
  }
}
