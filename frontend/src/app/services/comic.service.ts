import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Comic, ComicSource, CreateComicDto, UpdateComicDto, UpdateComicStatusDto } from '../models/comic.model';
import { Result } from '../models/book.model';
import { PagedResult } from '../models/paged-result.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ComicService {
  private readonly apiUrl = `${environment.apiUrl}/api/comics`;

  constructor(private http: HttpClient) {}

  getAll(searchTerm?: string, source?: ComicSource | '', page?: number, pageSize?: number): Observable<Result<PagedResult<Comic>>> {
    let params = new HttpParams();
    if (searchTerm) params = params.set('searchTerm', searchTerm);
    if (source) params = params.set('source', source);
    if (page) params = params.set('page', page);
    if (pageSize) params = params.set('pageSize', pageSize);
    return this.http.get<Result<PagedResult<Comic>>>(this.apiUrl, { params });
  }

  getById(id: string): Observable<Result<Comic>> {
    return this.http.get<Result<Comic>>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreateComicDto): Observable<Result<Comic>> {
    return this.http.post<Result<Comic>>(this.apiUrl, dto);
  }

  update(id: string, dto: UpdateComicDto): Observable<Result<Comic>> {
    return this.http.put<Result<Comic>>(`${this.apiUrl}/${id}`, dto);
  }

  updateStatus(id: string, dto: UpdateComicStatusDto): Observable<Result<Comic>> {
    return this.http.patch<Result<Comic>>(`${this.apiUrl}/${id}/status`, dto);
  }

  delete(id: string): Observable<Result<boolean>> {
    return this.http.delete<Result<boolean>>(`${this.apiUrl}/${id}`);
  }
}
