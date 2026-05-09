import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { timer, switchMap, filter, catchError, of, combineLatest } from 'rxjs';
import { toSignal, toObservable } from '@angular/core/rxjs-interop';
import { OeeMetrics, MachineStatus, Shift } from '../../../core/models/oee-metrics.model';
import { CatalogService } from '../../../core/services/catalog.service';
import { environment } from '../../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OeeService {
  private http = inject(HttpClient);
  private catalogService = inject(CatalogService);
  private apiUrl = `${environment.apiUrl}/api/Dashboard`;

  constructor() {
    this.catalogService.getMachines().subscribe(machines => {
      this._machines.set(machines);
      if (machines.length > 0) {
        this.setSelectedMachine(machines[0].id);
      }
    });
  }

  // Shifts state (Mocking database source for now)
  private readonly _shifts = signal<Shift[]>([
    { id: '1', name: 'MAÑANA', startTime: '06:00', endTime: '14:00' },
    { id: '2', name: 'TARDE', startTime: '14:00', endTime: '22:00' },
    { id: '3', name: 'NOCHE', startTime: '22:00', endTime: '06:00' }
  ]);
  public shifts = this._shifts.asReadonly();

  // Machines state
  private readonly _machines = signal<any[]>([]);
  public machines = this._machines.asReadonly();
  
  // Selected shift state
  private readonly _selectedShiftId = signal<string>('1');
  public selectedShiftId = this._selectedShiftId.asReadonly();

  // Selected machine state
  private readonly _selectedMachineId = signal<string>('00000000-0000-0000-0000-000000000000');
  public selectedMachineId = this._selectedMachineId.asReadonly();

  public setSelectedShift(shiftId: string) {
    this._selectedShiftId.set(shiftId);
  }

  public setSelectedMachine(machineId: string) {
    this._selectedMachineId.set(machineId);
  }

  // Smart Polling Pattern (DME Doc 15 Section 4) with Shift and Machine context
  private metrics$ = combineLatest([
    timer(0, 5000),
    toObservable(this._selectedShiftId),
    toObservable(this._selectedMachineId)
  ]).pipe(
    filter(([_, shiftId, machineId]) => 
      document.visibilityState === 'visible' && 
      machineId !== '00000000-0000-0000-0000-000000000000'
    ),
    switchMap(([_, shiftId, machineId]) => 
      this.http.get<OeeMetrics>(`${this.apiUrl}/machine/${machineId}/oee?shiftId=${shiftId}`).pipe(
        catchError(err => {
          console.warn('OEE API failed, using mock data for validation:', err);
          return of(this.getMockData(shiftId, machineId));
        })
      )
    )
  );

  private getMockData(shiftId: string, machineId: string): OeeMetrics {
    const shift = this._shifts().find(s => s.id === shiftId);
    const shiftName = shift ? shift.name : this._shifts()[0].name;

    // Simulate varying data based on shift for UX verification
    const randomModifier = shiftId === '1' ? 1 : shiftId === '2' ? 0.9 : 0.8;

    return {
      machineName: 'INYECTORA 01 (MOCK)',
      currentShiftName: shiftName,
      availability: Number((85.5 * randomModifier).toFixed(1)),
      performance: Number((92.0 * randomModifier).toFixed(1)),
      quality: Number((98.5 * randomModifier).toFixed(1)),
      oee: Number((77.5 * randomModifier).toFixed(1)),
      totalTime: '08:00:00',
      downtime: '00:45:00',
      totalProduced: 1200,
      totalScrap: 18,
      status: MachineStatus.RUNNING,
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

  public metrics = toSignal(this.metrics$);
}
