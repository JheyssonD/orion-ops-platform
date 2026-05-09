import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { AuthService, UserContext } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AuthService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should initialize with null context', () => {
    expect(service.user()).toBeNull();
    expect(service.isAuthenticated()).toBeFalsy();
  });

  it('should identify system admin correctly', () => {
    service.setUserContextForTest({
      id: '1',
      name: 'Admin',
      role: 'SystemAdmin',
      plantId: null,
      enabledFeatures: []
    });
    expect(service.isSystemAdmin()).toBeTruthy();
    expect(service.isPlantAdmin()).toBeFalsy();
    expect(service.isAdmin()).toBeTruthy();
  });

  it('should check permissions based on hierarchy', () => {
    // Set as SystemAdmin first
    service.setUserContextForTest({
      id: '1',
      name: 'Admin',
      role: 'SystemAdmin',
      plantId: null,
      enabledFeatures: []
    });
    // SystemAdmin (4) should have permission for Operator (2)
    expect(service.hasPermission('Operator')).toBeTruthy();
    
    // Switch to Operator
    service.setUserContextForTest({
      id: '2',
      name: 'Operator User',
      role: 'Operator',
      plantId: 'plant-1',
      enabledFeatures: []
    });

    expect(service.hasPermission('SystemAdmin')).toBeFalsy();
    expect(service.hasPermission('Operator')).toBeTruthy();
    expect(service.hasPermission('Viewer')).toBeTruthy();
  });

  it('should decouple plantId for SystemAdmin', () => {
    const adminContext: UserContext = {
      id: '1',
      name: 'Global Admin',
      role: 'SystemAdmin',
      plantId: null,
      enabledFeatures: []
    };
    
    service.setUserContextForTest(adminContext);
    expect(service.currentPlantId()).toBeNull();
  });
});
