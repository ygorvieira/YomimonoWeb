import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { BookFormComponent } from './book-form.component';
import { BookService } from '../../services/book.service';
import { AuthorService } from '../../services/author.service';
import { GenreService } from '../../services/genre.service';
import { AuthService } from '../../services/auth.service';
import { of } from 'rxjs';
import { ActivatedRoute } from '@angular/router';

describe('BookFormComponent', () => {
  let component: BookFormComponent;
  let fixture: ComponentFixture<BookFormComponent>;
  let bookService: jasmine.SpyObj<BookService>;
  let authService: jasmine.SpyObj<AuthService>;

  beforeEach(async () => {
    const bookSpy = jasmine.createSpyObj('BookService', ['create', 'getById', 'update']);
    const authorSpy = jasmine.createSpyObj('AuthorService', ['getAll', 'create']);
    const genreSpy = jasmine.createSpyObj('GenreService', ['getAll']);
    authService = jasmine.createSpyObj('AuthService', ['isAdmin']);
    authService.isAdmin.and.returnValue(false);

    authorSpy.getAll.and.returnValue(of({ valid: true, data: [], messages: [], statusCode: 200 }));
    genreSpy.getAll.and.returnValue(of({ valid: true, data: [], messages: [], statusCode: 200 }));

    await TestBed.configureTestingModule({
      imports: [BookFormComponent, HttpClientTestingModule, RouterTestingModule],
      providers: [
        { provide: BookService, useValue: bookSpy },
        { provide: AuthorService, useValue: authorSpy },
        { provide: GenreService, useValue: genreSpy },
        { provide: AuthService, useValue: authService },
        { provide: ActivatedRoute, useValue: { snapshot: { paramMap: { get: () => null } } } }
      ]
    }).compileComponents();

    bookService = TestBed.inject(BookService) as jasmine.SpyObj<BookService>;
    fixture = TestBed.createComponent(BookFormComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => expect(component).toBeTruthy());

  it('should be in create mode when no id', () => expect(component.isEditMode).toBeFalse());

  it('should call create on submit when in create mode', () => {
    bookService.create.and.returnValue(of({
      valid: true,
      data: {
        id: '1', title: 'Test', authorIds: ['a1'], authorNames: ['Author'],
        organizerIds: [], organizerNames: [],
        publicationYear: 2024, publisher: 'Pub',
        genreIds: ['g1'], genreNames: ['Ficção'], pageCount: 100,
        description: null, coverUrl: null, readingStatus: null, isLiked: false,
        isTradePaperback: false, editions: [], isDigital: false, reReadCount: 0, createdAt: '', updatedAt: ''
      },
      messages: ['Livro cadastrado com sucesso.'],
      statusCode: 201
    }));

    component.onSubmit();
    expect(bookService.create).toHaveBeenCalled();
  });

  it('should toggle author selection', () => {
    component.toggleAuthor('a1');
    expect(component.model.authorIds).toContain('a1');
    component.toggleAuthor('a1');
    expect(component.model.authorIds).not.toContain('a1');
  });

  it('should remove author', () => {
    component.model.authorIds = ['a1', 'a2'];
    component.removeAuthor('a1');
    expect(component.model.authorIds).toEqual(['a2']);
  });

  it('should toggle organizer selection', () => {
    component.toggleOrganizer('o1');
    expect(component.model.organizerIds).toContain('o1');
    component.toggleOrganizer('o1');
    expect(component.model.organizerIds).not.toContain('o1');
  });

  it('should add new author and select it when admin', () => {
    authService.isAdmin.and.returnValue(true);
    fixture.detectChanges();
    const authorSpy = TestBed.inject(AuthorService) as jasmine.SpyObj<AuthorService>;
    authorSpy.create.and.returnValue(of({
      valid: true,
      data: { id: 'new1', name: 'Novo Autor', createdAt: '', updatedAt: '' },
      messages: [],
      statusCode: 201
    }));

    component.newAuthorName = 'Novo Autor';
    component.addNewAuthor();

    expect(authorSpy.create).toHaveBeenCalledWith({ name: 'Novo Autor' });
    expect(component.authors.some(a => a.id === 'new1')).toBeTrue();
    expect(component.model.authorIds).toContain('new1');
    expect(component.newAuthorName).toBe('');
  });

  it('should not add empty author', () => {
    component.newAuthorName = '  ';
    component.addNewAuthor();
    const authorSpy = TestBed.inject(AuthorService) as jasmine.SpyObj<AuthorService>;
    expect(authorSpy.create).not.toHaveBeenCalled();
  });

  it('should show inline author creation only for admin', () => {
    authService.isAdmin.and.returnValue(true);
    fixture.detectChanges();
    component.authorDropdownOpen = true;
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.author-add-inline')).not.toBeNull();
  });

  it('should hide inline author creation and not create authors for non-admin', () => {
    fixture.detectChanges();
    component.authorDropdownOpen = true;
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.author-add-inline')).toBeNull();

    component.newAuthorName = 'Novo Autor';
    component.addNewAuthor();
    const authorSpy = TestBed.inject(AuthorService) as jasmine.SpyObj<AuthorService>;
    expect(authorSpy.create).not.toHaveBeenCalled();
  });

  describe('subtítulo e volume', () => {
    const savedBook = {
      id: '1', title: 'Berserk', subtitle: 'O Guerreiro Negro', volume: 3,
      authorIds: ['a1'], authorNames: ['Kentaro Miura'],
      organizerIds: [], organizerNames: [],
      publicationYear: 1990, publisher: 'Panini',
      genreIds: ['g1'], genreNames: ['Mangá'], pageCount: 220,
      description: null, coverUrl: null, readingStatus: null, isLiked: false,
      isTradePaperback: false, editions: [], isDigital: false, reReadCount: 0, createdAt: '', updatedAt: ''
    };
    const ok = (data: any) => of({ valid: true, data, messages: [], statusCode: 200 });

    it('should render subtitle and volume fields right after the title', async () => {
      fixture.detectChanges();
      await fixture.whenStable();
      const el: HTMLElement = fixture.nativeElement;
      const ids = Array.from(el.querySelectorAll('form input[id]')).map(i => i.id);
      expect(ids.slice(0, 3)).toEqual(['title', 'subtitle', 'volume']);

      const volume = el.querySelector('#volume') as HTMLInputElement;
      expect(volume.type).toBe('number');
      expect(volume.getAttribute('min')).toBe('1');
      expect(el.querySelector('label[for="subtitle"]')?.textContent).toContain('Subtítulo');
      expect(el.querySelector('label[for="volume"]')?.textContent).toContain('Volume');
    });

    it('should send subtitle and volume on create', () => {
      bookService.create.and.returnValue(ok(savedBook));
      component.model.subtitle = 'O Guerreiro Negro';
      component.model.volume = 3;

      component.onSubmit();

      const payload = bookService.create.calls.mostRecent().args[0];
      expect(payload.subtitle).toBe('O Guerreiro Negro');
      expect(payload.volume).toBe(3);
    });

    it('should send null subtitle and volume on create when left blank', () => {
      bookService.create.and.returnValue(ok(savedBook));
      component.model.subtitle = '  ';
      component.model.volume = null;

      component.onSubmit();

      const payload = bookService.create.calls.mostRecent().args[0];
      expect(payload.subtitle).toBeNull();
      expect(payload.volume).toBeNull();
    });

    it('should load subtitle and volume when editing', () => {
      bookService.getById.and.returnValue(ok(savedBook));

      component.loadBook('1');

      expect(component.model.subtitle).toBe('O Guerreiro Negro');
      expect(component.model.volume).toBe(3);
    });

    it('should send empty subtitle and volume 0 to clear them when editing', () => {
      bookService.getById.and.returnValue(ok(savedBook));
      bookService.update.and.returnValue(ok({ ...savedBook, subtitle: null, volume: null }));
      component.isEditMode = true;
      component.bookId = '1';
      component.loadBook('1');

      component.model.subtitle = '';
      component.model.volume = null;
      component.onSubmit();

      const dto = bookService.update.calls.mostRecent().args[1];
      expect(dto.subtitle).toBe('');
      expect(dto.volume).toBe(0);
    });
  });
});
