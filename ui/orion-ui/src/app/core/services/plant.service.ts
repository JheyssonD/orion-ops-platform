import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of } from 'rxjs';
import { Plant, CreatePlantRequest, UpdatePlantRequest } from '../models/plant.model';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class PlantService {
  private http = inject(HttpClient);
  private auth = inject(AuthService);
  private apiUrl = '/api/plants';

  /**
   * Obtiene la lista de plantas.
   * Si el usuario es SystemAdmin, obtiene todas.
   * Si es PlantAdmin, solo la suya (aunque usualmente el PlantAdmin no gestiona plantas).
   */
  public getPlants(): Observable<Plant[]> {
    // Nota: El filtrado real lo hace el backend basado en el TenantId/PlantId del JWT
    return this.http.get<Plant[]>(this.apiUrl).pipe(
      catchError(err => {
        console.error('Error fetching plants', err);
        return of([]); // Fallback seguro para entorno industrial
      })
    );
  }

  public createPlant(request: CreatePlantRequest): Observable<any> {
    if (!this.auth.isSystemAdmin()) {
      throw new Error('Solo el Administrador de Sistema puede crear plantas.');
    }
    return this.http.post(this.apiUrl, request);
  }

  public updatePlant(id: string, request: UpdatePlantRequest): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, request);
  }

  public deactivatePlant(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
