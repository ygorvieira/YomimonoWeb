import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ComicService } from './comic.service';
import { Comic, CreateComicDto } from '../models/comic.model';

describe('ComicService', () => {
  let service: ComicService;
  let httpMock: HttpTestingController;
  let apiUrl: string;

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [HttpClientTestingModule] });
    service = TestBed.inject(ComicService);
    httpMock = TestBed.inject(HttpTestingController);
    apiUrl = (service as any).apiUrl;
  });

  afterEach(() => httpMock.verify());

  const ok = <T>(data: T) => ({ valid: true, data, messages: [], statusCode: 200 });

  it('should get comics with filters and pagination', () => {
    service.getAll('Sand', 'Standalone', 2, 10).subscribe(result => expect(result.valid).toBeTrue());

    const req = httpMock.expectOne(r => r.url === apiUrl);
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('searchTerm')).toBe('Sand');
    expect(req.request.params.get('source')).toBe('Standalone');
    expect(req.request.params.get('page')).toBe('2');
    expect(req.request.params.get('pageSize')).toBe('10');
    req.flush(ok({ items: [], totalCount: 0, pageNumber: 2, pageSize: 10, totalPages: 0, hasNextPage: false, hasPrevPage: true }));
  });

  it('should omit empty filters', () => {
    service.getAll().subscribe();
    const req = httpMock.expectOne(r => r.url === apiUrl);
    expect(req.request.params.keys().length).toBe(0);
    req.flush(ok({ items: [], totalCount: 0, pageNumber: 1, pageSize: 50, totalPages: 0, hasNextPage: false, hasPrevPage: false }));
  });

  it('should get, create, update, update status and delete', () => {
    const dto: CreateComicDto = {
      name: 'Sandman', number: 1, authorIds: ['a1'], publicationYear: 1989, publisher: 'DC',
      genreIds: ['g1'], isLiked: false
    };

    service.getById('1').subscribe();
    expect(httpMock.expectOne(`${apiUrl}/1`).request.method).toBe('GET');

    service.create(dto).subscribe();
    const create = httpMock.expectOne(apiUrl);
    expect(create.request.method).toBe('POST');
    expect(create.request.body).toEqual(dto);

    service.update('1', { name: 'Outro' }).subscribe();
    expect(httpMock.expectOne(`${apiUrl}/1`).request.method).toBe('PUT');

    service.updateStatus('1', { isLiked: true }).subscribe();
    expect(httpMock.expectOne(`${apiUrl}/1/status`).request.method).toBe('PATCH');

    service.delete('1').subscribe();
    expect(httpMock.expectOne(`${apiUrl}/1`).request.method).toBe('DELETE');
  });
});
