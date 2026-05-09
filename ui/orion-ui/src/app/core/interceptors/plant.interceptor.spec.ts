import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { plantInterceptor } from './plant.interceptor';
import { AuthService } from '../services/auth.service';

describe('plantInterceptor', () => {
  let httpClient: HttpClient;
  let httpMock: HttpTestingController;
  let authService: AuthService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        provideHttpClient(withInterceptors([plantInterceptor])),
        provideHttpClientTesting()
      ]
    });

    httpClient = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    authService = TestBed.inject(AuthService);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should add X-Plant-Id header if plantId is present in context', () => {
    const plantId = 'test-plant-uuid';
    authService.setUserContextForTest({
      id: '1',
      name: 'Test User',
      role: 'PlantAdmin',
      plantId: plantId,
      enabledFeatures: []
    });

    httpClient.get('/api/test').subscribe();

    const req = httpMock.expectOne('/api/test');
    expect(req.request.headers.has('X-Plant-Id')).toBeTruthy();
    expect(req.request.headers.get('X-Plant-Id')).toBe(plantId);
  });

  it('should NOT add X-Plant-Id header if plantId is null (SystemAdmin)', () => {
    authService.setUserContextForTest({
      id: '1',
      name: 'System Admin',
      role: 'SystemAdmin',
      plantId: null,
      enabledFeatures: []
    });

    httpClient.get('/api/test').subscribe();

    const req = httpMock.expectOne('/api/test');
    expect(req.request.headers.has('X-Plant-Id')).toBeFalsy();
  });
});
