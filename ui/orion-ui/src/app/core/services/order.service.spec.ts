import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { OrderService } from './order.service';
import { ProductionOrder, OrderState, OperationStatus } from '../models/order.model';
import { AuthService } from './auth.service';
import { signal } from '@angular/core';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;
  let authServiceMock: any;

  const mockOrders: ProductionOrder[] = [
    {
      id: 'ord-1',
      plantId: 'plant-1',
      orderNumber: 'OP-2024-001',
      productId: 'prod-A',
      productName: 'Eje de Transmisión',
      targetQuantity: 100,
      scheduledStartDate: new Date(),
      state: OrderState.Released,
      operations: [
        { id: 'op-1', productionOrderId: 'ord-1', sequence: 10, operationId: 'Corte', workCenterId: 'm-1', standardTime: 2, status: OperationStatus.Pending, quantityOk: 0, quantityScrap: 0 }
      ]
    }
  ];

  beforeEach(() => {
    authServiceMock = {
      userContext: signal({ role: 'PlantAdmin', plantId: 'plant-1', isAuthenticated: true }),
      isAdmin: signal(true)
    };

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        OrderService,
        { provide: AuthService, useValue: authServiceMock }
      ]
    });

    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch orders for the current plant', () => {
    service.getOrders().subscribe(orders => {
      expect(orders.length).toBe(1);
      expect(orders[0].orderNumber).toBe('OP-2024-001');
    });

    const req = httpMock.expectOne('/api/production/orders');
    expect(req.request.method).toBe('GET');
    req.flush(mockOrders);
  });

  it('should send start operation command correctly', () => {
    service.startOperation('ord-1', 'op-1').subscribe();

    const req = httpMock.expectOne('/api/production/orders/ord-1/operations/op-1/start');
    expect(req.request.method).toBe('POST');
    req.flush({ success: true });
  });

  it('should send completion command with scrap data', () => {
    const completionData = {
      orderId: 'ord-1',
      operationId: 'op-1',
      quantityOk: 95,
      scrapItems: [{ defectId: 'def-1', quantity: 5, notes: 'Fractura térmica' }]
    };

    service.completeOperation(completionData).subscribe();

    const req = httpMock.expectOne('/api/production/orders/ord-1/operations/op-1/complete');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ quantityOk: 95, scrapItems: completionData.scrapItems });
    req.flush({ success: true });
  });
});
