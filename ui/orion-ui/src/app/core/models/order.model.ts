export enum OrderState {
  Planned = 0,
  Released = 1,
  InProgress = 2,
  Completed = 3,
  Cancelled = 4
}

export enum OperationStatus {
  Pending = 0,
  InProgress = 1,
  Completed = 2,
  Skipped = 3
}

export interface OrderOperation {
  id: string;
  productionOrderId: string;
  sequence: number;
  operationId: string;
  workCenterId: string;
  standardTime: number;
  status: OperationStatus;
  actualStartTime?: Date;
  actualEndTime?: Date;
  quantityOk: number;
  quantityScrap: number;
}

export interface ProductionOrder {
  id: string;
  plantId: string;
  orderNumber: string;
  productId: string;
  productName?: string; // Enriquecido en el frontend
  targetQuantity: number;
  scheduledStartDate: Date;
  state: OrderState;
  operations: OrderOperation[];
}

export interface StartOperationRequest {
  orderId: string;
  operationId: string;
}

export interface CompleteOperationRequest {
  orderId: string;
  operationId: string;
  quantityOk: number;
  scrapItems: Array<{
    defectId: string;
    quantity: number;
    notes?: string;
  }>;
}

export interface CreateOrderRequest {
  orderNumber: string;
  productId: string;
  processId: string;
  quantity: number;
  scheduledStartDate: string;
}
