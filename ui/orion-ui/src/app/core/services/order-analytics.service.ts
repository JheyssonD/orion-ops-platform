import { Injectable } from '@angular/core';
import { ProductionOrder, OrderState } from '../models/order.model';

export interface OrderSummary {
  totalOrders: number;
  activeOrders: number;
  plannedOrders: number;
  completedOrders: number;
  cancelledOrders: number;
  wipPercentage: number;
}

@Injectable({
  providedIn: 'root'
})
export class OrderAnalyticsService {

  /**
   * Calcula un resumen ejecutivo basado en la lista de órdenes.
   */
  public calculateSummary(orders: ProductionOrder[]): OrderSummary {
    if (!orders || orders.length === 0) {
      return {
        totalOrders: 0,
        activeOrders: 0,
        plannedOrders: 0,
        completedOrders: 0,
        cancelledOrders: 0,
        wipPercentage: 0
      };
    }

    const total = orders.length;
    const active = orders.filter(o => o.state === OrderState.InProgress).length;
    const planned = orders.filter(o => o.state === OrderState.Planned).length;
    const completed = orders.filter(o => o.state === OrderState.Completed).length;
    const cancelled = orders.filter(o => o.state === OrderState.Cancelled).length;

    return {
      totalOrders: total,
      activeOrders: active,
      plannedOrders: planned,
      completedOrders: completed,
      cancelledOrders: cancelled,
      wipPercentage: Number(((active / total) * 100).toFixed(2))
    };
  }
}
