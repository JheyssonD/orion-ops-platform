import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../core/services/order.service';
import { ProductionOrder, OrderState, OperationStatus } from '../../core/models/order.model';
import { AuthService } from '../../core/services/auth.service';
import { HasRoleDirective } from '../../shared/directives/has-role.directive';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, HasRoleDirective],
  templateUrl: './orders.component.html',
  styleUrl: './orders.component.scss'
})
export class OrdersComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  public readonly auth = inject(AuthService);

  public orders = signal<ProductionOrder[]>([]);
  public isLoading = signal(false);
  public selectedOrder = signal<ProductionOrder | null>(null);
  public filterStatus = signal<OrderState | 'all'>('all');

  // Filtro reactivo de órdenes
  public filteredOrders = computed(() => {
    const all = this.orders();
    const filter = this.filterStatus();
    if (filter === 'all') return all;
    return all.filter(o => o.state === filter);
  });

  public ngOnInit() {
    this.loadOrders();
  }

  public loadOrders() {
    this.isLoading.set(true);
    this.orderService.getOrders().subscribe({
      next: (data) => {
        this.orders.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  public selectOrder(order: ProductionOrder) {
    this.selectedOrder.set(order);
  }

  public closeOrderDetails() {
    this.selectedOrder.set(null);
  }

  public setFilter(status: OrderState | 'all') {
    this.filterStatus.set(status);
  }

  public startOperation(orderId: string, operationId: string) {
    this.orderService.startOperation(orderId, operationId).subscribe({
      next: () => {
        this.loadOrders(); // Recargar para ver estado actualizado
        // Si la orden seleccionada es la misma, actualizarla (idealmente usaría un store)
      }
    });
  }

  public getStatusLabel(state: OrderState): string {
    switch(state) {
      case OrderState.Planned: return 'Planeada';
      case OrderState.Released: return 'Liberada';
      case OrderState.InProgress: return 'En Curso';
      case OrderState.Completed: return 'Completada';
      case OrderState.Cancelled: return 'Cancelada';
      default: return 'Desconocido';
    }
  }

  public getOpStatusClass(status: OperationStatus): string {
    switch(status) {
      case OperationStatus.Pending: return 'bg-slate-800 border-slate-700 text-slate-500';
      case OperationStatus.InProgress: return 'bg-orion-cyan/10 border-orion-cyan text-orion-cyan animate-pulse';
      case OperationStatus.Completed: return 'bg-orion-success/10 border-orion-success text-orion-success';
      case OperationStatus.Skipped: return 'bg-slate-800 border-slate-700 text-slate-600 opacity-50';
      default: return '';
    }
  }
}
