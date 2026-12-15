import {
  Component,
  inject,
  OnInit,
  signal,
  computed,
  ChangeDetectionStrategy,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../core/services/order.service';
import { OrderAnalyticsService, OrderSummary } from '../../core/services/order-analytics.service';
import { ProductionOrder, OrderState } from '../../core/models/order.model';

@Component({
  selector: 'app-orders-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './orders-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './orders-dashboard.component.scss',
})
export class OrdersDashboardComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly analyticsService = inject(OrderAnalyticsService);

  public orders = signal<ProductionOrder[]>([]);
  public isLoading = signal(false);

  public summary = computed<OrderSummary>(() => {
    return this.analyticsService.calculateSummary(this.orders());
  });

  public ngOnInit() {
    this.loadData();
  }

  public loadData() {
    this.isLoading.set(true);
    this.orderService.getOrders().subscribe({
      next: (data) => {
        this.orders.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  public getStatusPercentage(count: number): number {
    const total = this.orders().length;
    if (total === 0) return 0;
    return (count / total) * 100;
  }
}
