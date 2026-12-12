import { ComponentFixture, TestBed, fakeAsync, tick } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { ActivatedRoute, Router, convertToParamMap } from '@angular/router';
import { ComicFormComponent } from './comic-form.component';
import { ComicService } from '../../services/comic.service';
import { AuthService } from '../../services/auth.service';
import { Comic } from '../../models/comic.model';

describe('ComicFormComponent', () => {
  let fixture: ComponentFixture<ComicFormComponent>;
  let component: ComicFormComponent;
  let httpMock: HttpTestingController;
  let apiUrl: string;

  const setup = async (id: string | null, isAdmin = false) => {
    await TestBed.configureTestingModule({
      imports: [ComicFormComponent, HttpClientTestingModule, RouterTestingModule],
      providers: [{ provide: ActivatedRoute, useValue: { snapshot: { paramMap: convertToParamMap(id ? { id } : {}) } } }]
    }).compileComponents();

    spyOn(TestBed.inject(AuthService), 'isAdmin').and.returnValue(isAdmin);
    fixture = TestBed.createComponent(ComicFormComponent);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    apiUrl = (TestBed.inject(ComicService) as any).apiUrl;
  };

  const flushCatalogs = () => {
    httpMock.match(r => r.url.endsWith('/api/authors') || r.url.endsWith('/api/genres'))
      .forEach(r => r.flush({ valid: true, data: [], messages: [], statusCode: 200 }));
  };

  afterEach(() => httpMock.verify());

  it('should create a standalone comic', fakeAsync(async () => {
    await setup(null);
    const router = TestBed.inject(Router);
    spyOn(router, 'navigate');
    fixture.detectChanges();
    flushCatalogs();

    expect(component.isEditMode).toBeFalse();
    component.model.name = 'Sandman';
    component.model.number = 1;
    component.model.authorIds = ['a1'];
    component.model.genreIds = ['g1'];
    component.model.publisher = 'DC';
    component.onSubmit();

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body.name).toBe('Sandman');
    expect(req.request.body.number).toBe(1);
    expect(req.request.body.organizerIds).toBeNull();
    req.flush({ valid: true, data: { id: 'c1' }, messages: [], statusCode: 201 });
    tick(1500);

    expect(component.successMessage).toContain('HQ cadastrada');
    expect(router.navigate).toHaveBeenCalledWith(['/comics']);
  }));

  it('should load and update an existing comic', fakeAsync(async () => {
    await setup('c1');
    const router = TestBed.inject(Router);
    spyOn(router, 'navigate');
    fixture.detectChanges();
    flushCatalogs();

    const existing: Partial<Comic> = {
      id: 'c1', name: 'Saga', number: 7, source: 'Standalone', authorIds: ['a1'], organizerIds: ['a2'],
      publicationYear: 2012, publisher: 'Image', genreIds: ['g1'], isLiked: true, isDigital: false
    };
    httpMock.expectOne(`${apiUrl}/c1`).flush({ valid: true, data: existing, messages: [], statusCode: 200 });

    expect(component.isEditMode).toBeTrue();
    expect(component.model.name).toBe('Saga');
    expect(component.hasOrganizers).toBeTrue();

    component.model.number = 8;
    component.onSubmit();

    const req = httpMock.expectOne(`${apiUrl}/c1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body.number).toBe(8);
    req.flush({ valid: true, data: existing, messages: [], statusCode: 200 });
    tick(1500);

    expect(component.successMessage).toContain('HQ atualizada');
    expect(router.navigate).toHaveBeenCalledWith(['/comics']);
  }));

  const booksUrl = (r: { url: string }) => r.url.endsWith('/api/books');

  it('should load a comic from a book for editing, with its book selected', fakeAsync(async () => {
    await setup('e1');
    fixture.detectChanges();
    flushCatalogs();

    httpMock.expectOne(`${apiUrl}/e1`).flush({
      valid: true,
      data: { id: 'e1', name: 'Batman', number: 1, source: 'Book', bookId: 'b1', bookTitle: 'Encadernado',
              authorIds: ['a1'], organizerIds: [], genreIds: ['g1'], publisher: 'DC', publicationYear: 1987,
              isLiked: false, isDigital: false },
      messages: [], statusCode: 200
    });

    expect(component.errorMessage).toBe('');
    expect(component.model.name).toBe('Batman');
    expect(component.selectedBook).toEqual({ id: 'b1', title: 'Encadernado' });
  }));

  it('should search books by title and create a comic linked to the selected book', fakeAsync(async () => {
    await setup(null);
    spyOn(TestBed.inject(Router), 'navigate');
    fixture.detectChanges();
    flushCatalogs();

    component.bookSearchTerm = 'Enca';
    component.searchBooks();
    const search = httpMock.expectOne(booksUrl);
    expect(search.request.params.get('searchTerm')).toBe('Enca');
    search.flush({ valid: true, data: { items: [{ id: 'b1', title: 'Encadernado' }], totalCount: 1, pageNumber: 1,
                   pageSize: 20, totalPages: 1, hasNextPage: false, hasPrevPage: false }, messages: [], statusCode: 200 });
    expect(component.bookResults.length).toBe(1);

    component.selectBook(component.bookResults[0]);
    component.model.name = 'Batman';
    component.model.number = 1;
    component.onSubmit();

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body.bookId).toBe('b1');
    expect(req.request.body.publisher).toBeNull();
    expect(req.request.body.publicationYear).toBeNull();
    req.flush({ valid: true, data: { id: 'c1' }, messages: [], statusCode: 201 });
    tick(1500);
  }));

  it('should link an existing standalone comic to a book on update', fakeAsync(async () => {
    await setup('c1');
    spyOn(TestBed.inject(Router), 'navigate');
    fixture.detectChanges();
    flushCatalogs();
    httpMock.expectOne(`${apiUrl}/c1`).flush({
      valid: true, data: { id: 'c1', name: 'Saga', number: 1, source: 'Standalone', authorIds: ['a1'], organizerIds: [],
                           genreIds: ['g1'], publisher: 'Image', publicationYear: 2012, isLiked: false, isDigital: false },
      messages: [], statusCode: 200
    });

    component.selectBook({ id: 'b2', title: 'Coletânea' });
    component.onSubmit();

    const req = httpMock.expectOne(`${apiUrl}/c1`);
    expect(req.request.body.bookId).toBe('b2');
    expect(req.request.body.removeFromBook).toBeFalse();
    req.flush({ valid: true, data: {}, messages: [], statusCode: 200 });
    tick(1500);
  }));

  it('should remove the comic from its book on update when the book is cleared', fakeAsync(async () => {
    await setup('e1');
    spyOn(TestBed.inject(Router), 'navigate');
    fixture.detectChanges();
    flushCatalogs();
    httpMock.expectOne(`${apiUrl}/e1`).flush({
      valid: true, data: { id: 'e1', name: 'Batman', number: 1, source: 'Book', bookId: 'b1', bookTitle: 'Encadernado',
                           authorIds: ['a1'], organizerIds: [], genreIds: ['g1'], publisher: 'DC', publicationYear: 1987,
                           isLiked: false, isDigital: false },
      messages: [], statusCode: 200
    });

    component.clearBook();
    component.onSubmit();

    const req = httpMock.expectOne(`${apiUrl}/e1`);
    expect(req.request.body.removeFromBook).toBeTrue();
    expect(req.request.body.bookId).toBeNull();
    req.flush({ valid: true, data: {}, messages: [], statusCode: 200 });
    tick(1500);
  }));

  it('should let admin add a new author inline and select it', fakeAsync(async () => {
    await setup(null, true);
    fixture.detectChanges();
    flushCatalogs();

    component.authorDropdownOpen = true;
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.author-add-inline')).not.toBeNull();

    component.newAuthorName = '  Alan Moore ';
    component.addNewAuthor();

    const req = httpMock.expectOne(r => r.url.endsWith('/api/authors') && r.method === 'POST');
    expect(req.request.body).toEqual({ name: 'Alan Moore' });
    req.flush({ valid: true, data: { id: 'a9', name: 'Alan Moore' }, messages: [], statusCode: 201 });

    expect(component.authors.map(a => a.id)).toContain('a9');
    expect(component.model.authorIds).toContain('a9');
    expect(component.newAuthorName).toBe('');
  }));

  it('should not offer inline author creation to non-admin', fakeAsync(async () => {
    await setup(null, false);
    fixture.detectChanges();
    flushCatalogs();

    component.authorDropdownOpen = true;
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.author-add-inline')).toBeNull();
  }));
});
