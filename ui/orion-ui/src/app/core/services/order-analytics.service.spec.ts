import { TestBed } from '@angular/core/testing';
import { OrderAnalyticsService } from './order-analytics.service';
import { ProductionOrder, OrderState } from '../models/order.model';

describe('OrderAnalyticsService', () => {
  let service: OrderAnalyticsService;

  const mockOrders: ProductionOrder[] = [
    {
      id: '1', plantId: 'p1', orderNumber: 'A', productId: 'p1', targetQuantity: 100,
      scheduledStartDate: new Date('2024-01-01'), state: OrderState.Completed, operations: []
    },
    {
      id: '2', plantId: 'p1', orderNumber: 'B', productId: 'p1', targetQuantity: 100,
      scheduledStartDate: new Date('2024-01-01'), state: OrderState.InProgress, operations: []
    },
    {
      id: '3', plantId: 'p1', orderNumber: 'C', productId: 'p1', targetQuantity: 100,
      scheduledStartDate: new Date('2024-01-01'), state: OrderState.Planned, operations: []
    }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [OrderAnalyticsService]
    });
    service = TestBed.inject(OrderAnalyticsService);
  });

  it('should calculate summary metrics correctly', () => {
    const summary = service.calculateSummary(mockOrders);
    
    expect(summary.totalOrders).toBe(3);
    expect(summary.activeOrders).toBe(1); // InProgress
    expect(summary.plannedOrders).toBe(1); // Planned
    expect(summary.completedOrders).toBe(1); // Completed
  });

  it('should calculate WIP percentage', () => {
    const summary = service.calculateSummary(mockOrders);
    expect(summary.wipPercentage).toBe(33.33); // 1 active out of 3 total
  });
});
