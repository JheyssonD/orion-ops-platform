import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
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
   * Obtiene la lista de todos los usuarios (Solo SystemAdmin).
   */
  public getUsers(): Observable<User[]> {
    return this.http.get<User[]>(this.apiUrl).pipe(
      catchError(err => {
        console.error('Error fetching users', err);
        return of([]);
      })
    );
  }

  /**
   * Crea un nuevo usuario en el sistema.
   */
  public createUser(request: CreateUserRequest): Observable<any> {
    if (!this.auth.isSystemAdmin()) {
      throw new Error('Acceso denegado. Se requieren privilegios de Administrador de Sistema.');
    }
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
