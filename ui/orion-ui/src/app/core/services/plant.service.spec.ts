import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { PlantService } from './plant.service';
import { Plant } from '../models/plant.model';
import { AuthService } from './auth.service';
import { signal } from '@angular/core';

describe('PlantService', () => {
  let service: PlantService;
  let httpMock: HttpTestingController;
  let authServiceMock: any;

  const mockPlants: Plant[] = [
    { id: '1', name: 'Planta Norte', identifier: 'p-norte', isActive: true, createdAt: new Date(), features: ['oee-dashboard'] },
    { id: '2', name: 'Planta Sur', identifier: 'p-sur', isActive: true, createdAt: new Date(), features: ['orders'] }
  ];

  beforeEach(() => {
    const userContextSignal = signal({ role: 'SystemAdmin', plantId: null, isAuthenticated: true });
    authServiceMock = {
      userContext: userContextSignal,
      isSystemAdmin: signal(true),
      isPlantAdmin: signal(false)
    };

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        PlantService,
        { provide: AuthService, useValue: authServiceMock }
      ]
    });

    service = TestBed.inject(PlantService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all plants when role is SystemAdmin', () => {
    service.getPlants().subscribe(plants => {
      expect(plants.length).toBe(2);
      expect(plants).toEqual(mockPlants);
    });

    const req = httpMock.expectOne('/api/plants');
    expect(req.request.method).toBe('GET');
    req.flush(mockPlants);
  });

  it('should handle plant creation', () => {
    const newPlant = { name: 'Planta Nueva', identifier: 'p-nueva', features: [] };
    
    service.createPlant(newPlant).subscribe(response => {
      expect(response).toBeTruthy();
    });

    const req = httpMock.expectOne('/api/plants');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(newPlant);
    req.flush({ success: true });
  });

  it('should block plant creation if user is NOT SystemAdmin', () => {
    // Switch to PlantAdmin (who cannot create plants)
    authServiceMock.isSystemAdmin.set(false);
    
    const newPlant = { name: 'Unauthorized', identifier: 'p-unauth', features: [] };
    
    expect(() => {
      service.createPlant(newPlant);
    }).toThrow('Solo el Administrador de Sistema puede crear plantas.');
  });
});
