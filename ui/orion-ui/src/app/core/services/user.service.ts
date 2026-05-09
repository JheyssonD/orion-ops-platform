import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, of } from 'rxjs';
import { User, CreateUserRequest } from '../models/user.model';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private http = inject(HttpClient);
  private auth = inject(AuthService);
  private apiUrl = '/api/admin/users';

  /**
   * Obtiene la lista de usuarios.
   * - SystemAdmin: obtiene todos los usuarios del sistema.
   * - PlantAdmin: obtiene únicamente los usuarios de su planta (CBAC — DME §07.16).
   */
  public getUsers(): Observable<User[]> {
    const plantId = this.auth.currentPlantId();
    let params = new HttpParams();
    if (this.auth.isPlantAdmin() && plantId) {
      params = params.set('plantId', plantId);
    }

    return this.http.get<User[]>(this.apiUrl, { params }).pipe(
      catchError(err => {
        console.error('Error fetching users', err);
        return of([]);
      })
    );
  }

  /**
   * Crea un nuevo usuario. Permitido para SystemAdmin y PlantAdmin.
   * El backend valida que el PlantAdmin solo pueda crear usuarios en su planta.
   */
  public createUser(request: CreateUserRequest): Observable<any> {
    return this.http.post(this.apiUrl, request);
  }

  /**
   * Actualiza el estado de activación de un usuario.
   */
  public toggleUserStatus(userId: string, isActive: boolean): Observable<any> {
    const action = isActive ? 'activate' : 'deactivate';
    return this.http.post(`${this.apiUrl}/${userId}/${action}`, {});
  }

  /**
   * Elimina un usuario (Uso restringido).
   */
  public deleteUser(userId: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${userId}`);
  }
}
