import '../../../../test-setup';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { PlantManagementComponent } from './plants.component';
import { AuthService } from '../../../core/services/auth.service';

describe('PlantManagementComponent', () => {
  let component: PlantManagementComponent;
  let fixture: ComponentFixture<PlantManagementComponent>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        HttpClientTestingModule,
        ReactiveFormsModule
      ],
      providers: [
        { provide: AuthService, useValue: { user: () => ({ role: 'SystemAdmin' }) } }
      ]
    }).overrideComponent(PlantManagementComponent, {
      set: { templateUrl: '', styleUrl: '' }
    }).compileComponents();

    fixture = TestBed.createComponent(PlantManagementComponent);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load plants on init', () => {
    const req = httpMock.expectOne('/api/admin/plants');
    expect(req.request.method).toBe('GET');
    req.flush([{ id: '1', name: 'Test Plant', identifier: 'test', isActive: true, features: [] }]);
    
    expect(component.plants().length).toBe(1);
  });

  it('should validate form before submission', () => {
    // Handle initial load
    httpMock.expectOne('/api/admin/plants').flush([]);

    component.openCreateModal();
    component.plantForm.patchValue({ name: '', identifier: '' });
    
    expect(component.plantForm.invalid).toBeTruthy();
    
    component.submitCreate();
    // No POST should be made
    httpMock.expectNone({ method: 'POST', url: '/api/admin/plants' });
  });

  it('should submit correct data on create', () => {
    // Handle initial load
    httpMock.expectOne('/api/admin/plants').flush([]);

    component.openCreateModal();
    component.plantForm.patchValue({ 
      name: 'Nueva Planta', 
      identifier: 'nueva-p' 
    });
    
    component.submitCreate();
    
    const req = httpMock.expectOne({ method: 'POST', url: '/api/admin/plants' });
    expect(req.request.body.name).toBe('Nueva Planta');
    
    req.flush({ plantId: 'new-id' });
    
    // Should reload plants
    httpMock.expectOne({ method: 'GET', url: '/api/admin/plants' }).flush([]);
    expect(component.isModalOpen()).toBeFalsy();
  });
});
