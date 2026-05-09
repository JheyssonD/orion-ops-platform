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
   * Obtiene las órdenes de producción.
   * El filtrado por PlantId se realiza automáticamente en el backend vía X-Plant-Id interceptor.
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
   * Libera una orden para que pueda ser iniciada (Solo Admin).
   */
  public releaseOrder(orderId: string): Observable<any> {
    if (!this.auth.isAdmin()) {
      throw new Error('Solo el administrador puede liberar órdenes de producción.');
    }
    return this.http.post(`${this.apiUrl}/${orderId}/release`, {});
  }
}
