import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of } from 'rxjs';
import { ProductionOrder, StartOperationRequest, CompleteOperationRequest } from '../models/order.model';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private http = inject(HttpClient);
  private auth = inject(AuthService);
  private apiUrl = '/api/production/orders';

  /**
   * Obtiene las órdenes de producción filtradas por la planta del usuario.
   * El header X-Plant-Id (inyectado por PlantInterceptor) hace el filtrado en el backend.
   */
  public getOrders(): Observable<ProductionOrder[]> {
    return this.http.get<ProductionOrder[]>(this.apiUrl).pipe(
      catchError(err => {
        console.error('Error fetching production orders', err);
        return of([]);
      })
    );
  }

  /**
   * Inicia una operación específica de una orden.
   */
  public startOperation(orderId: string, operationId: string): Observable<any> {
    const url = `${this.apiUrl}/${orderId}/operations/${operationId}/start`;
    return this.http.post(url, {});
  }

  /**
   * Completa una operación reportando cantidades buenas y scrap.
   */
  public completeOperation(request: CompleteOperationRequest): Observable<any> {
    const url = `${this.apiUrl}/${request.orderId}/operations/${request.operationId}/complete`;
    return this.http.post(url, {
      quantityOk: request.quantityOk,
      scrapItems: request.scrapItems
    });
  }

  /**
   * Libera una orden para que pueda ser iniciada (Solo PlantAdmin).
   */
  public releaseOrder(orderId: string): Observable<any> {
    if (!this.auth.isAdmin()) {
      throw new Error('Solo el administrador puede liberar órdenes de producción.');
    }
    return this.http.post(`${this.apiUrl}/${orderId}/release`, {});
  }

  bulkReleaseOrders(orderIds: string[]): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/bulk-release`, { orderIds });
  }

  bulkCancelOrders(orderIds: string[]): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/bulk-cancel`, { orderIds });
  }

  /**
   * Cancela una orden de producción (Solo PlantAdmin).
   */
  public cancelOrder(orderId: string): Observable<any> {
    if (!this.auth.isAdmin()) {
      throw new Error('Solo el administrador puede cancelar órdenes de producción.');
    }
    return this.http.post(`${this.apiUrl}/${orderId}/cancel`, {});
  }

  /**
   * Crea una nueva orden de producción (Solo PlantAdmin).
   */
  public createOrder(request: any): Observable<any> {
    if (!this.auth.isAdmin()) {
      throw new Error('Solo el administrador puede crear órdenes de producción.');
    }
    return this.http.post(this.apiUrl, request);
  }
}
