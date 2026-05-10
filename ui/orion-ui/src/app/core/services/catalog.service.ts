import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Product {
  id: string;
  name: string;
  sku: string;
}

export interface WorkCenter {
  id: string;
  name: string;
  description?: string;
}

export interface Operation {
  id: string;
  name: string;
  code: string;
  standardTimeInMinutes: number;
}

export interface RoutingStep {
  sequence: number;
  operationId: string;
  workCenterId: string;
  standardTime: number;
  requiredSequences: number[];
}

export interface Routing {
  id: string;
  name: string;
  code: string;
  version: string;
  steps: RoutingStep[];
}

export interface Machine {
  id: string;
  name: string;
  code: string;
  workCenterName: string;
}

@Injectable({
  providedIn: 'root'
})
export class CatalogService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/catalogs`;

  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.apiUrl}/products`);
  }

  createProduct(product: Partial<Product>): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/products`, product);
  }

  getWorkCenters(): Observable<WorkCenter[]> {
    return this.http.get<WorkCenter[]>(`${this.apiUrl}/work-centers`);
  }

  createWorkCenter(workCenter: Partial<WorkCenter>): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/work-centers`, workCenter);
  }

  getMachines(): Observable<Machine[]> {
    return this.http.get<Machine[]>(`${this.apiUrl}/machines`);
  }

  createMachine(machine: Partial<Machine>): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/machines`, machine);
  }

  getOperations(): Observable<Operation[]> {
    return this.http.get<Operation[]>(`${this.apiUrl}/operations`);
  }

  getRoutings(): Observable<Routing[]> {
    return this.http.get<Routing[]>(`${this.apiUrl}/processes`);
  }

  createRouting(routing: any): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/processes`, routing);
  }
}
