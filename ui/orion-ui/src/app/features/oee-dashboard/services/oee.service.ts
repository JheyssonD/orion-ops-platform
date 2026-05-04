import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { timer, switchMap, filter, tap, catchError, of } from 'rxjs';
import { toSignal } from '@angular/core/rxjs-interop';
import { OeeMetrics } from '../../../core/models/oee-metrics.model';

@Injectable({
  providedIn: 'root'
})
export class OeeService {
  private http = inject(HttpClient);
  private apiUrl = '/api/Dashboard'; // Base URL

  // Smart Polling Pattern (DME Doc 15 Section 4)
  private metrics$ = timer(0, 5000).pipe(
    filter(() => document.visibilityState === 'visible'),
    switchMap(() => this.http.get<OeeMetrics>(`${this.apiUrl}/machine/00000000-0000-0000-0000-000000000000/oee`)),
    catchError(err => {
      console.warn('OEE API failed, using mock data for validation:', err);
      return of(this.getMockData());
    })
  );

  private getMockData(): OeeMetrics {
    return {
      machineName: 'INYECTORA 01 (MOCK)',
      currentShiftName: 'TURNO MAÑANA',
      availability: 85.5,
      performance: 92.0,
      quality: 98.5,
      oee: 77.5,
      totalTime: '08:00:00',
      downtime: '00:45:00',
      totalProduced: 1200,
      totalScrap: 18,
      status: 'Running',
      topDowntimeReasons: [
        { name: 'Cambio de Molde', value: 30 },
        { name: 'Falta de Material', value: 10 },
        { name: 'Ajuste de Parámetros', value: 5 }
      ],
      topDefects: [
        { name: 'Rebabas', value: 10 },
        { name: 'Rechupe', value: 5 },
        { name: 'Manchas', value: 3 }
      ]
    };
  }

  // Expose as Readonly Signal
  public metrics = toSignal(this.metrics$);
  
  // Alternative: Manual refresh signal
  private _loading = signal(false);
  public loading = this._loading.asReadonly();
}
