import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { AuthorListComponent } from './author-list.component';
import { AuthorService } from '../../services/author.service';
import { AuthService } from '../../services/auth.service';

describe('AuthorListComponent', () => {
  let fixture: ComponentFixture<AuthorListComponent>;
  let authService: jasmine.SpyObj<AuthService>;

  function setup(isAdmin: boolean): HTMLElement {
    const serviceSpy = jasmine.createSpyObj('AuthorService', ['getAll', 'delete']);
    serviceSpy.getAll.and.returnValue(of({
      valid: true,
      data: [{ id: '1', name: 'Item', createdAt: '', updatedAt: '' }],
      messages: [],
      statusCode: 200
    }));
    authService = jasmine.createSpyObj('AuthService', ['isAdmin']);
    authService.isAdmin.and.returnValue(isAdmin);

    TestBed.configureTestingModule({
      imports: [AuthorListComponent],
      providers: [
        provideRouter([]),
        { provide: AuthorService, useValue: serviceSpy },
        { provide: AuthService, useValue: authService }
      ]
    });

    fixture = TestBed.createComponent(AuthorListComponent);
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  it('should show create, edit and delete actions for admin', () => {
    const el = setup(true);
    expect(el.querySelector('.btn-primary')).not.toBeNull();
    expect(el.querySelector('.btn-edit')).not.toBeNull();
    expect(el.querySelector('.btn-delete')).not.toBeNull();
  });

  it('should hide create, edit and delete actions for regular users', () => {
    const el = setup(false);
    expect(el.textContent).toContain('Item');
    expect(el.querySelector('.btn-primary')).toBeNull();
    expect(el.querySelector('.btn-edit')).toBeNull();
    expect(el.querySelector('.btn-delete')).toBeNull();
  });
});
