import '../../../../test-setup';
import { describe, it, expect, beforeEach } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { UserManagementComponent } from './users.component';

describe('UserManagementComponent', () => {
  let component: UserManagementComponent;
  let fixture: ComponentFixture<UserManagementComponent>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        HttpClientTestingModule,
        ReactiveFormsModule
      ]
    }).overrideComponent(UserManagementComponent, {
      set: { templateUrl: '', styleUrl: '' }
    }).compileComponents();

    fixture = TestBed.createComponent(UserManagementComponent);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load users and plants on init', () => {
    const userReq = httpMock.expectOne('/api/users');
    userReq.flush([{ id: '1', email: 'test@orion.com', roleName: 'Admin', plantName: 'Planta A', isActive: true }]);

    const plantReq = httpMock.expectOne('/api/admin/plants');
    plantReq.flush([{ id: 'p1', name: 'Planta A' }]);

    expect(component.users().length).toBe(1);
    expect(component.plants().length).toBe(1);
  });

  it('should invalidate form for wrong email', () => {
    // Handle initial load
    httpMock.expectOne('/api/users').flush([]);
    httpMock.expectOne('/api/admin/plants').flush([]);

    component.openCreateModal();
    component.userForm.patchValue({ email: 'wrong-email', password: '123' });
    
    expect(component.userForm.get('email')?.invalid).toBeTruthy();
  });

  it('should submit correct user data', () => {
    // Handle initial load
    httpMock.expectOne('/api/users').flush([]);
    httpMock.expectOne('/api/admin/plants').flush([]);

    component.openCreateModal();
    component.userForm.patchValue({ 
      email: 'new@orion.com', 
      password: 'password123',
      plantId: 'p1',
      roleId: 'r1'
    });

    component.submitCreate();

    const req = httpMock.expectOne({ method: 'POST', url: '/api/users' });
    expect(req.request.body.email).toBe('new@orion.com');
    req.flush({ id: 'new-id' });

    // Should reload users
    httpMock.expectOne('/api/users').flush([]);
    expect(component.isModalOpen()).toBeFalsy();
  });
});
