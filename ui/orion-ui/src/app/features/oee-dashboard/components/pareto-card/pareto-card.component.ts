import { Component, Input, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

interface ParetoItem {
  name: string;
  value: number;
}

@Component({
  selector: 'app-pareto-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pareto-card.component.html',
  styleUrl: './pareto-card.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ParetoCardComponent {
  @Input() title: string = '';
  @Input() icon: string = '';
  @Input() items: ParetoItem[] = [];
  @Input() unit: string = 'MIN';
  @Input() progressClass: string = 'progress-neon-amber';
  @Input() valueColorClass: string = 'text-orion-amber';

  calculateWidth(value: number): number {
    if (!this.items || this.items.length === 0) return 0;
    const max = Math.max(...this.items.map(i => i.value));
    return max > 0 ? (value / max) * 100 : 0;
  }
}
