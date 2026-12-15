import {
  Component,
  inject,
  OnInit,
  signal,
  computed,
  ChangeDetectionStrategy,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OrderService } from '../../core/services/order.service';
import { ThemeService } from '../../core/services/theme.service';
import { ProductionOrder, OrderState, OperationStatus } from '../../core/models/order.model';
import { AuthService } from '../../core/services/auth.service';
import { IfRoleDirective } from '../../core/directives/if-role.directive';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, IfRoleDirective, FormsModule],
  templateUrl: './orders.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './orders.component.scss',
})
export class OrdersComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly http = inject(HttpClient);
  public readonly auth = inject(AuthService);
  public readonly themeService = inject(ThemeService);

  public orders = signal<ProductionOrder[]>([]);
  public isLoading = signal(false);
  public selectedOrder = signal<ProductionOrder | null>(null);
  public filterStatus = signal<OrderState | 'all'>('all');

  // Option 2: View States
  public viewMode = signal<'grid' | 'list'>('grid');
  public selectedOrderIds = signal<Set<string>>(new Set());

  // Option 1: Search & Catalogs
  public productSearch = signal('');
  public selectedProcessSteps = signal<any[]>([]);

  // Modal States
  public isCreateModalOpen = signal(false);
  public isCompleteModalOpen = signal(false);
  public isCancelConfirmOpen = signal(false);
  public isReleaseConfirmOpen = signal(false);

  // Form Data
  public activeOp = signal<{ orderId: string; opId: string } | null>(null);
  public completeForm = {
    quantityOk: 0,
    scrapItems: [] as any[],
  };

  public createForm = {
    orderNumber: '',
    productId: '',
    processId: '',
    quantity: 0,
    scheduledStartDate: new Date().toISOString().split('T')[0],
  };

  // Catalog Data
  public products = signal<any[]>([]);
  public processes = signal<any[]>([]);

  // Filtro reactivo de órdenes (Filtro + Búsqueda)
  public filteredOrders = computed(() => {
    let list = this.orders();
    const filter = this.filterStatus();
    const search = this.productSearch().toLowerCase();

    if (filter !== 'all') {
      list = list.filter((o) => o.state === filter);
    }

    if (search) {
      list = list.filter(
        (o) =>
          o.orderNumber.toLowerCase().includes(search) ||
          (o.productName || '').toLowerCase().includes(search),
      );
    }

    return list;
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
      error: () => this.isLoading.set(false),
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
      next: () => this.loadOrders(),
    });
  }

  public openCreateModal() {
    this.isCreateModalOpen.set(true);
    this.loadCatalogs();
  }

  public toggleView() {
    this.viewMode.update((v) => (v === 'grid' ? 'list' : 'grid'));
    this.selectedOrderIds.set(new Set());
  }

  public toggleSelection(id: string) {
    const current = new Set(this.selectedOrderIds());
    if (current.has(id)) current.delete(id);
    else current.add(id);
    this.selectedOrderIds.set(current);
  }

  public onProcessChange() {
    const processId = this.createForm.processId;
    const process = this.processes().find((p) => p.id === processId);
    if (process && process.operations) {
      this.selectedProcessSteps.set(process.operations);
    } else {
      this.selectedProcessSteps.set([]);
    }
  }

  private loadCatalogs() {
    this.http.get<any[]>('/api/catalogs/products').subscribe((data) => this.products.set(data));
    this.http.get<any[]>('/api/routing').subscribe((data) => this.processes.set(data));
  }

  public submitCreate() {
    this.orderService.createOrder(this.createForm).subscribe({
      next: () => {
        this.isCreateModalOpen.set(false);
        this.loadOrders();
      },
    });
  }

  public openCompleteModal(orderId: string, opId: string, targetQty: number) {
    this.activeOp.set({ orderId, opId });
    this.completeForm.quantityOk = targetQty;
    this.completeForm.scrapItems = [];
    this.isCompleteModalOpen.set(true);
  }

  public addScrapItem() {
    this.completeForm.scrapItems.push({ defectId: '', quantity: 0, notes: '' });
  }

  public removeScrapItem(index: number) {
    this.completeForm.scrapItems.splice(index, 1);
  }

  public submitComplete() {
    const op = this.activeOp();
    if (!op) return;

    this.orderService
      .completeOperation({
        orderId: op.orderId,
        operationId: op.opId,
        quantityOk: this.completeForm.quantityOk,
        scrapItems: this.completeForm.scrapItems,
      })
      .subscribe({
        next: () => {
          this.isCompleteModalOpen.set(false);
          this.loadOrders();
          this.closeOrderDetails();
        },
      });
  }

  public submitRelease() {
    const order = this.selectedOrder();
    if (!order) return;
    this.orderService.releaseOrder(order.id).subscribe({
      next: () => {
        this.isReleaseConfirmOpen.set(false);
        this.loadOrders();
        this.closeOrderDetails();
      },
    });
  }

  public submitCancel() {
    const order = this.selectedOrder();
    if (!order) return;
    this.orderService.cancelOrder(order.id).subscribe({
      next: () => {
        this.isCancelConfirmOpen.set(false);
        this.loadOrders();
        this.closeOrderDetails();
      },
    });
  }

  public submitBulkRelease() {
    const ids = Array.from(this.selectedOrderIds());
    if (ids.length === 0) return;

    this.isLoading.set(true);
    this.orderService.bulkReleaseOrders(ids).subscribe({
      next: (count) => {
        console.log(`Successfully released ${count} orders`);
        this.selectedOrderIds.set(new Set());
        this.loadOrders();
      },
      error: () => this.isLoading.set(false),
    });
  }

  public submitBulkCancel() {
    const ids = Array.from(this.selectedOrderIds());
    if (ids.length === 0) return;

    this.isLoading.set(true);
    this.orderService.bulkCancelOrders(ids).subscribe({
      next: (count) => {
        console.log(`Successfully cancelled ${count} orders`);
        this.selectedOrderIds.set(new Set());
        this.loadOrders();
      },
      error: () => this.isLoading.set(false),
    });
  }

  public getStatusLabel(state: OrderState): string {
    switch (state) {
      case OrderState.Planned:
        return 'Planeada';
      case OrderState.Released:
        return 'Liberada';
      case OrderState.InProgress:
        return 'En Curso';
      case OrderState.Completed:
        return 'Completada';
      case OrderState.Cancelled:
        return 'Cancelada';
      default:
        return 'Desconocido';
    }
  }

  public getOpStatusClass(status: OperationStatus): string {
    const isDark = this.themeService.currentTheme() === 'dark';
    switch (status) {
      case OperationStatus.Pending:
        return isDark
          ? 'bg-slate-800 border-slate-700 text-slate-500'
          : 'bg-slate-100 border-slate-200 text-slate-400';
      case OperationStatus.InProgress:
        return 'bg-orion-cyan/10 border-orion-cyan text-orion-cyan animate-pulse';
      case OperationStatus.Completed:
        return 'bg-emerald-500/10 border-emerald-500/50 text-emerald-600';
      case OperationStatus.Skipped:
        return isDark
          ? 'bg-slate-800 border-slate-700 text-slate-600 opacity-50'
          : 'bg-slate-50 border-slate-200 text-slate-300 opacity-50';
      default:
        return '';
    }
  }
}
