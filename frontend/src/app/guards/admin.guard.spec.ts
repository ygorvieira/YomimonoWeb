import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { adminGuard } from './admin.guard';

describe('adminGuard', () => {
  let authService: jasmine.SpyObj<AuthService>;
  let router: jasmine.SpyObj<Router>;

  beforeEach(() => {
    const authSpy = jasmine.createSpyObj('AuthService', ['isLoggedIn', 'isAdmin']);
    const routerSpy = jasmine.createSpyObj('Router', ['parseUrl']);

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: authSpy },
        { provide: Router, useValue: routerSpy }
      ]
    });

    authService = TestBed.inject(AuthService) as jasmine.SpyObj<AuthService>;
    router = TestBed.inject(Router) as jasmine.SpyObj<Router>;
  });

  const mockRoute = {} as ActivatedRouteSnapshot;
  const mockState = {} as RouterStateSnapshot;

  it('should allow admin users', () => {
    authService.isLoggedIn.and.returnValue(true);
    authService.isAdmin.and.returnValue(true);

    const result = TestBed.runInInjectionContext(() => adminGuard(mockRoute, mockState));

    expect(result).toBeTrue();
  });

  it('should redirect non-admin users to books', () => {
    authService.isLoggedIn.and.returnValue(true);
    authService.isAdmin.and.returnValue(false);
    router.parseUrl.and.returnValue('/books' as any);

    TestBed.runInInjectionContext(() => adminGuard(mockRoute, mockState));

    expect(router.parseUrl).toHaveBeenCalledWith('/books');
  });

  it('should redirect anonymous users to login', () => {
    authService.isLoggedIn.and.returnValue(false);
    authService.isAdmin.and.returnValue(false);
    router.parseUrl.and.returnValue('/login' as any);

    TestBed.runInInjectionContext(() => adminGuard(mockRoute, mockState));

    expect(router.parseUrl).toHaveBeenCalledWith('/login');
  });
});
