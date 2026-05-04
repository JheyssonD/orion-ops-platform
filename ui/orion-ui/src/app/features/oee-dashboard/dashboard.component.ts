import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OeeService } from './services/oee.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent {
  public oeeService = inject(OeeService);

  get statusColor() {
    const status = this.oeeService.metrics()?.status;
    return {
      'bg-green-500': status === 'Running',
      'bg-red-500': status === 'Down',
      'bg-slate-500': status === 'Idle'
    };
  }

  public calculateWidth(value: number, items: any[]): number {
    if (!items || items.length === 0) return 0;
    const max = Math.max(...items.map(i => i.value));
    return max > 0 ? (value / max) * 100 : 0;
  }
}
