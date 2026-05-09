import { Component, Input, ChangeDetectionStrategy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ThemeService } from '../../../../core/services/theme.service';

@Component({
  selector: 'app-kpi-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './kpi-card.component.html',
  styleUrl: './kpi-card.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class KpiCardComponent {
  public themeService = inject(ThemeService);
  @Input() title: string = '';
  @Input() value?: number;
  @Input() unit: string = '%';
  @Input() icon: string = '';
  @Input() borderSide: boolean = true;
  @Input() borderColor: string = '';
  @Input() showProgress: boolean = true;
  @Input() progressClass: string = 'progress-neon-cyan';
  @Input() valueSizeClass: string = 'text-4xl';
}
