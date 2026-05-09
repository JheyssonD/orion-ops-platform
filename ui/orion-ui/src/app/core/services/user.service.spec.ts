import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { UserService } from './user.service';
import { User, CreateUserRequest } from '../models/user.model';
import { AuthService } from './auth.service';
import { signal } from '@angular/core';

describe('UserService', () => {
  let service: UserService;
  let httpMock: HttpTestingController;
  let authServiceMock: any;

  const mockUsers: User[] = [
    { id: '1', email: 'admin@orion.com', name: 'Global Admin', role: 'SystemAdmin', plantId: null, isActive: true, createdAt: new Date() },
    { id: '2', email: 'op@orion.com', name: 'Operator 1', role: 'Operator', plantId: 'plant-1', isActive: true, createdAt: new Date() }
  ];

  beforeEach(() => {
    authServiceMock = {
      isSystemAdmin: signal(true)
    };

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        UserService,
        { provide: AuthService, useValue: authServiceMock }
      ]
    });

    service = TestBed.inject(UserService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch all users', () => {
    service.getUsers().subscribe(users => {
      expect(users.length).toBe(2);
      expect(users).toEqual(mockUsers);
    });

    const req = httpMock.expectOne('/api/admin/users');
    expect(req.request.method).toBe('GET');
    req.flush(mockUsers);
  });

  it('should handle user creation', () => {
    const newUser: CreateUserRequest = {
      email: 'new@orion.com',
      name: 'New User',
      role: 'PlantAdmin',
      plantId: 'plant-2'
    };

    service.createUser(newUser).subscribe(response => {
      expect(response).toBeTruthy();
    });

    const req = httpMock.expectOne('/api/admin/users');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(newUser);
    req.flush({ success: true });
  });

  it('should throw error if non-admin tries to create user', () => {
    authServiceMock.isSystemAdmin.set(false);
    
    expect(() => {
      service.createUser({} as any);
    }).toThrow('Acceso denegado. Se requieren privilegios de Administrador de Sistema.');
  });
});
