import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { ComicListComponent } from './comic-list.component';
import { ComicService } from '../../services/comic.service';
import { Comic } from '../../models/comic.model';
import { PagedResult } from '../../models/paged-result.model';

describe('ComicListComponent', () => {
  let component: ComicListComponent;
  let fixture: ComponentFixture<ComicListComponent>;
  let httpMock: HttpTestingController;
  let apiUrl: string;

  const comic = (overrides: Partial<Comic>): Comic => ({
    id: 'c1', name: 'Sandman', number: 1, source: 'Standalone', bookId: null, bookTitle: null,
    authorIds: ['a1'], authorNames: ['Neil Gaiman'], organizerIds: [], organizerNames: [],
    publicationYear: 1989, publisher: 'DC', genreIds: ['g1'], genreNames: ['Fantasia'],
    description: null, pageCount: 32, coverUrl: null, readingStatus: null, isLiked: false,
    isDigital: false, createdAt: '', updatedAt: '', ...overrides
  });

  const page = (items: Comic[]): PagedResult<Comic> => ({
    items, totalCount: items.length, pageNumber: 1, pageSize: 50, totalPages: 1, hasNextPage: false, hasPrevPage: false
  });

  const flushList = (items: Comic[]) => {
    const req = httpMock.expectOne(r => r.url === apiUrl && r.method === 'GET');
    req.flush({ valid: true, data: page(items), messages: [], statusCode: 200 });
    fixture.detectChanges();
    return req;
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ComicListComponent, HttpClientTestingModule, RouterTestingModule]
    }).compileComponents();

    fixture = TestBed.createComponent(ComicListComponent);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    apiUrl = (TestBed.inject(ComicService) as any).apiUrl;
  });

  afterEach(() => httpMock.verify());

  it('should load comics from books and standalone on init', () => {
    fixture.detectChanges();
    flushList([
      comic({ id: 'e1', name: 'Batman', number: 404, source: 'Book', bookId: 'b1', bookTitle: 'Batman: Ano Um' }),
      comic({})
    ]);

    expect(component.comics.length).toBe(2);
    const text: string = fixture.nativeElement.textContent;
    expect(text).toContain('Batman: Ano Um');
    expect(text).toContain('Avulsa');
  });

  it('should offer edit/delete for every comic and link book editions to the book', () => {
    fixture.detectChanges();
    flushList([
      comic({ id: 'e1', name: 'Batman', number: 404, source: 'Book', bookId: 'b1', bookTitle: 'Batman: Ano Um' }),
      comic({})
    ]);

    const rows: HTMLElement[] = Array.from(fixture.nativeElement.querySelectorAll('tbody tr'));
    expect(rows[0].querySelector('.btn-edit')?.getAttribute('href')).toBe('/comics/e1/edit');
    expect(rows[0].querySelector('.btn-delete')).not.toBeNull();
    expect(rows[0].querySelector('a.btn-detail')?.getAttribute('href')).toBe('/books/b1');
    expect(rows[1].querySelector('.btn-edit')?.getAttribute('href')).toBe('/comics/c1/edit');
    expect(rows[1].querySelector('.btn-delete')).not.toBeNull();
    expect(rows[1].querySelector('a.btn-detail')).toBeNull();
  });

  it('should delete comic from a book after confirmation', () => {
    const confirmSpy = spyOn(window, 'confirm').and.returnValue(true);
    fixture.detectChanges();
    flushList([comic({ id: 'e1', source: 'Book', bookId: 'b1', bookTitle: 'Encadernado' })]);

    component.deleteComic(component.comics[0]);

    expect(confirmSpy.calls.mostRecent().args[0]).toContain('Encadernado');
    const req = httpMock.expectOne(`${apiUrl}/e1`);
    expect(req.request.method).toBe('DELETE');
    req.flush({ valid: true, data: true, messages: [], statusCode: 200 });
    expect(component.comics.length).toBe(0);
  });

  it('should toggle like of comic from a book', () => {
    fixture.detectChanges();
    flushList([comic({ id: 'e1', source: 'Book', bookId: 'b1' })]);

    component.toggleLike(component.comics[0]);

    const req = httpMock.expectOne(`${apiUrl}/e1/status`);
    expect(req.request.body).toEqual({ isLiked: true });
    req.flush({ valid: true, data: comic({ id: 'e1', isLiked: true }), messages: [], statusCode: 200 });
    expect(component.comics[0].isLiked).toBeTrue();
  });

  it('should show a cover thumbnail left of the name, with the placeholder when there is no cover', () => {
    fixture.detectChanges();
    flushList([
      comic({ id: 'e1', name: 'Batman', number: 404, source: 'Book', bookId: 'b1', bookTitle: 'Batman: Ano Um', coverUrl: 'https://example.com/batman.jpg' }),
      comic({})
    ]);

    const rows: HTMLElement[] = Array.from(fixture.nativeElement.querySelectorAll('tbody tr'));
    const firstCell = (row: HTMLElement) => row.querySelector('td') as HTMLElement;
    const thumb = (row: HTMLElement) => firstCell(row).querySelector('img.cover-thumb') as HTMLImageElement;

    expect(thumb(rows[0]).getAttribute('src')).toBe('https://example.com/batman.jpg');
    expect(thumb(rows[0]).getAttribute('alt')).toBe('Capa de Batman');
    expect(firstCell(rows[0]).textContent).toContain('Batman');
    expect(thumb(rows[1]).getAttribute('src')).toBe('cover-placeholder.svg');
  });

  it('should reload from first page when source filter changes', () => {
    fixture.detectChanges();
    flushList([]);

    component.currentPage = 3;
    component.filterSource = 'Book';
    component.onFilterChange();

    const req = httpMock.expectOne(r => r.url === apiUrl);
    expect(req.request.params.get('source')).toBe('Book');
    expect(req.request.params.get('page')).toBe('1');
    req.flush({ valid: true, data: page([]), messages: [], statusCode: 200 });
  });

  it('should delete standalone comic after confirmation', () => {
    spyOn(window, 'confirm').and.returnValue(true);
    fixture.detectChanges();
    flushList([comic({})]);

    component.deleteComic(component.comics[0]);

    const req = httpMock.expectOne(`${apiUrl}/c1`);
    expect(req.request.method).toBe('DELETE');
    req.flush({ valid: true, data: true, messages: [], statusCode: 200 });
    expect(component.comics.length).toBe(0);
  });

  it('should toggle like of standalone comic', () => {
    fixture.detectChanges();
    flushList([comic({})]);

    component.toggleLike(component.comics[0]);

    const req = httpMock.expectOne(`${apiUrl}/c1/status`);
    expect(req.request.body).toEqual({ isLiked: true });
    req.flush({ valid: true, data: comic({ isLiked: true }), messages: [], statusCode: 200 });
    expect(component.comics[0].isLiked).toBeTrue();
  });
});
