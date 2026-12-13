import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ComicService } from '../../services/comic.service';
import { Comic, ComicSource } from '../../models/comic.model';
import { CoverThumbComponent } from '../cover-thumb/cover-thumb.component';

@Component({
  selector: 'app-comic-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CoverThumbComponent],
  templateUrl: './comic-list.component.html'
})
export class ComicListComponent implements OnInit {
  comics: Comic[] = [];
  loading = false;
  errorMessage = '';

  filterSearchTerm = '';
  filterSource: ComicSource | '' = '';

  currentPage = 1;
  pageSize = 50;
  totalPages = 0;
  totalCount = 0;

  constructor(private comicService: ComicService) {}

  ngOnInit(): void {
    this.loadComics();
  }

  get pageNumbers(): number[] {
    const pages: number[] = [];
    const start = Math.max(1, this.currentPage - 2);
    const end = Math.min(this.totalPages, this.currentPage + 2);
    for (let i = start; i <= end; i++) pages.push(i);
    return pages;
  }

  loadComics(): void {
    this.loading = true;
    this.errorMessage = '';
    this.comicService.getAll(
      this.filterSearchTerm || undefined,
      this.filterSource,
      this.currentPage,
      this.pageSize
    ).subscribe({
      next: (result) => {
        if (result.valid) {
          this.comics = result.data.items;
          this.totalCount = result.data.totalCount;
          this.currentPage = result.data.pageNumber;
          this.pageSize = result.data.pageSize;
          this.totalPages = result.data.totalPages;
        } else {
          this.errorMessage = result.messages?.join(', ') || 'Erro ao carregar HQs.';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = err.error?.messages?.join(', ') || 'Erro de conexão com o servidor.';
        this.loading = false;
      }
    });
  }

  onFilterChange(): void {
    this.currentPage = 1;
    this.loadComics();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) return;
    this.currentPage = page;
    this.loadComics();
  }

  deleteComic(comic: Comic): void {
    const message = comic.source === 'Book'
      ? `Tem certeza que deseja excluir esta HQ? Ela também sairá do livro "${comic.bookTitle}".`
      : 'Tem certeza que deseja excluir esta HQ?';
    if (!confirm(message)) return;
    this.comicService.delete(comic.id).subscribe({
      next: (result) => {
        if (result.valid) {
          this.comics = this.comics.filter(c => c.id !== comic.id);
          this.totalCount--;
        }
      },
      error: (err) => this.errorMessage = err.error?.messages?.join(', ') || 'Erro ao excluir HQ.'
    });
  }

  toggleLike(comic: Comic): void {
    this.comicService.updateStatus(comic.id, { isLiked: !comic.isLiked }).subscribe({
      next: (result) => { if (result.valid) comic.isLiked = result.data.isLiked; }
    });
  }

  private readonly statusCycle = [null, 'Lendo', 'Lido', 'Relendo', 'Relido', 'Abandonado'] as const;

  cycleStatus(comic: Comic): void {
    const currentIdx = this.statusCycle.indexOf(comic.readingStatus as typeof this.statusCycle[number]);
    const nextStatus = this.statusCycle[(currentIdx + 1) % this.statusCycle.length];
    this.comicService.updateStatus(comic.id, { readingStatus: nextStatus }).subscribe({
      next: (result) => { if (result.valid) comic.readingStatus = result.data.readingStatus; }
    });
  }
}
