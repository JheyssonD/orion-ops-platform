import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OeeService } from './services/oee.service';
import { ThemeService } from '../../core/services/theme.service';
import { KpiCardComponent } from './components/kpi-card/kpi-card.component';
import { ParetoCardComponent } from './components/pareto-card/pareto-card.component';
import { MachineStatus } from '../../core/models/oee-metrics.model';
import { HasRoleDirective } from '../../shared/directives/has-role.directive';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, KpiCardComponent, ParetoCardComponent, HasRoleDirective],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DashboardComponent {
  public oeeService = inject(OeeService);
  public themeService = inject(ThemeService);

  get statusColor() {
    const status = this.oeeService.metrics()?.status;
    return {
      'bg-orion-success': status === MachineStatus.RUNNING,
      'bg-orion-danger': status === MachineStatus.DOWN,
      'bg-slate-500': status === MachineStatus.IDLE
    };
  }

  onShiftChange(event: any) {
    this.oeeService.setSelectedShift(event.target.value);
  }

  onMachineChange(event: any) {
    this.oeeService.setSelectedMachine(event.target.value);
  }
}
