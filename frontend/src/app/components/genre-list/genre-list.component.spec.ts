import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { GenreListComponent } from './genre-list.component';
import { GenreService } from '../../services/genre.service';
import { AuthService } from '../../services/auth.service';

describe('GenreListComponent', () => {
  let fixture: ComponentFixture<GenreListComponent>;
  let authService: jasmine.SpyObj<AuthService>;

  function setup(isAdmin: boolean): HTMLElement {
    const serviceSpy = jasmine.createSpyObj('GenreService', ['getAll', 'delete']);
    serviceSpy.getAll.and.returnValue(of({
      valid: true,
      data: [{ id: '1', name: 'Item', createdAt: '', updatedAt: '' }],
      messages: [],
      statusCode: 200
    }));
    authService = jasmine.createSpyObj('AuthService', ['isAdmin']);
    authService.isAdmin.and.returnValue(isAdmin);

    TestBed.configureTestingModule({
      imports: [GenreListComponent],
      providers: [
        provideRouter([]),
        { provide: GenreService, useValue: serviceSpy },
        { provide: AuthService, useValue: authService }
      ]
    });

    fixture = TestBed.createComponent(GenreListComponent);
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
