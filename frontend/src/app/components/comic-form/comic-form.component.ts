import { Component, OnInit, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ComicService } from '../../services/comic.service';
import { BookService } from '../../services/book.service';
import { AuthorService } from '../../services/author.service';
import { GenreService } from '../../services/genre.service';
import { AuthService } from '../../services/auth.service';
import { CreateComicDto, UpdateComicDto } from '../../models/comic.model';
import { Author } from '../../models/author.model';
import { Genre } from '../../models/genre.model';

@Component({
  selector: 'app-comic-form',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './comic-form.component.html'
})
export class ComicFormComponent implements OnInit {
  isEditMode = false;
  comicId: string | null = null;

  /** Livro (encadernado) ao qual a HQ pertence. Com livro, os campos vazios herdam dele. */
  selectedBook: BookOption | null = null;
  /** Livro da HQ ao carregar, para saber se o vínculo mudou. */
  private originalBookId: string | null = null;
  bookSearchTerm = '';
  bookResults: BookOption[] = [];
  bookDropdownOpen = false;
  loading = false;
  submitting = false;
  errorMessage = '';
  successMessage = '';
  authors: Author[] = [];
  genres: Genre[] = [];

  authorDropdownOpen = false;
  organizerDropdownOpen = false;
  genreDropdownOpen = false;
  hasOrganizers = false;
  authorSearchTerm = '';
  organizerSearchTerm = '';
  genreSearchTerm = '';
  newAuthorName = '';
  /** Só o admin pode criar autores (spec 005). */
  isAdmin = false;

  model: CreateComicDto = {
    name: '',
    number: 1,
    authorIds: [],
    publicationYear: null,
    publisher: '',
    genreIds: [],
    description: null,
    pageCount: null,
    coverUrl: null,
    readingStatus: null,
    isLiked: false,
    organizerIds: [],
    isDigital: false
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private comicService: ComicService,
    private bookService: BookService,
    private authorService: AuthorService,
    private genreService: GenreService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.isAdmin = this.authService.isAdmin();
    this.authorService.getAll().subscribe({
      next: (result) => { if (result.valid) this.authors = result.data; },
      error: (err) => this.errorMessage = err.error?.messages?.join(', ') || 'Erro ao carregar autores.'
    });
    this.genreService.getAll().subscribe({
      next: (result) => { if (result.valid) this.genres = result.data; },
      error: (err) => this.errorMessage = err.error?.messages?.join(', ') || 'Erro ao carregar gêneros.'
    });

    this.comicId = this.route.snapshot.paramMap.get('id');
    if (this.comicId) {
      this.isEditMode = true;
      this.loadComic(this.comicId);
    }
  }

  loadComic(id: string): void {
    this.loading = true;
    this.comicService.getById(id).subscribe({
      next: (result) => {
        if (!result.valid) {
          this.errorMessage = result.messages?.join(', ') || 'HQ não encontrada.';
        } else {
          const comic = result.data;
          this.model = {
            name: comic.name,
            number: comic.number,
            authorIds: [...(comic.authorIds ?? [])],
            publicationYear: comic.publicationYear ?? null,
            publisher: comic.publisher ?? '',
            genreIds: [...(comic.genreIds ?? [])],
            description: comic.description ?? null,
            pageCount: comic.pageCount ?? null,
            coverUrl: comic.coverUrl ?? null,
            readingStatus: comic.readingStatus ?? null,
            isLiked: comic.isLiked,
            organizerIds: [...(comic.organizerIds ?? [])],
            isDigital: comic.isDigital
          };
          this.hasOrganizers = (comic.organizerIds?.length ?? 0) > 0;
          if (comic.source === 'Book' && comic.bookId) {
            this.selectedBook = { id: comic.bookId, title: comic.bookTitle ?? '' };
            this.originalBookId = comic.bookId;
          }
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = err.error?.messages?.join(', ') || 'Erro de conexão com o servidor.';
        this.loading = false;
      }
    });
  }

  private filterByName<T extends { name: string }>(items: T[], term: string): T[] {
    if (!term.trim()) return items;
    const lower = term.toLowerCase();
    return items.filter(i => i.name.toLowerCase().includes(lower));
  }

  get filteredAuthors(): Author[] { return this.filterByName(this.authors, this.authorSearchTerm); }
  get filteredOrganizers(): Author[] { return this.filterByName(this.authors, this.organizerSearchTerm); }
  get filteredGenres(): Genre[] { return this.filterByName(this.genres, this.genreSearchTerm); }
  get selectedAuthors(): Author[] { return this.authors.filter(a => this.model.authorIds.includes(a.id)); }
  get selectedOrganizers(): Author[] { return this.authors.filter(a => (this.model.organizerIds ?? []).includes(a.id)); }
  get selectedGenres(): Genre[] { return this.genres.filter(g => this.model.genreIds.includes(g.id)); }

  @HostListener('document:click', ['$event'])
  closeDropdown(event: Event): void {
    const target = event.target as HTMLElement;
    if (this.authorDropdownOpen && !target.closest('.author-select')) this.authorDropdownOpen = false;
    if (this.organizerDropdownOpen && !target.closest('.organizer-select')) this.organizerDropdownOpen = false;
    if (this.genreDropdownOpen && !target.closest('.genre-select')) this.genreDropdownOpen = false;
    if (this.bookDropdownOpen && !target.closest('.book-select')) this.bookDropdownOpen = false;
  }

  searchBooks(): void {
    const term = this.bookSearchTerm.trim();
    this.bookService.getAll(undefined, undefined, undefined, term || undefined, 1, 20).subscribe({
      next: (result) => {
        if (result.valid) {
          this.bookResults = result.data.items.map(b => ({ id: b.id, title: b.title }));
          this.bookDropdownOpen = true;
        }
      },
      error: (err) => this.errorMessage = err.error?.messages?.join(', ') || 'Erro ao buscar livros.'
    });
  }

  selectBook(book: BookOption): void {
    this.selectedBook = { id: book.id, title: book.title };
    this.bookDropdownOpen = false;
    this.bookSearchTerm = '';
  }

  clearBook(): void {
    this.selectedBook = null;
  }

  private toggle(list: string[], id: string): string[] {
    return list.includes(id) ? list.filter(x => x !== id) : [...list, id];
  }

  toggleAuthor(id: string): void { this.model.authorIds = this.toggle(this.model.authorIds, id); }
  toggleOrganizer(id: string): void { this.model.organizerIds = this.toggle(this.model.organizerIds ?? [], id); }
  toggleGenre(id: string): void { this.model.genreIds = this.toggle(this.model.genreIds, id); }
  removeAuthor(id: string): void { this.model.authorIds = this.model.authorIds.filter(x => x !== id); }
  removeOrganizer(id: string): void { this.model.organizerIds = (this.model.organizerIds ?? []).filter(x => x !== id); }
  removeGenre(id: string): void { this.model.genreIds = this.model.genreIds.filter(x => x !== id); }

  addNewAuthor(): void {
    const name = this.newAuthorName.trim();
    if (!name || !this.isAdmin) return;
    this.authorService.create({ name }).subscribe({
      next: (result) => {
        if (result.valid) {
          this.authors = [...this.authors, result.data];
          this.model.authorIds = [...this.model.authorIds, result.data.id];
          this.newAuthorName = '';
        } else {
          this.errorMessage = result.messages?.join(', ') || 'Erro ao adicionar autor.';
        }
      },
      error: (err) => this.errorMessage = err.error?.messages?.join(', ') || 'Erro ao adicionar autor.'
    });
  }

  selectedNames(items: { name: string }[], placeholder: string): string {
    return items.length > 0 ? items.map(i => i.name).join(', ') : placeholder;
  }

  onSubmit(): void {
    this.submitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    const payload: CreateComicDto = { ...this.model };
    if (!payload.pageCount) payload.pageCount = null;
    if (!payload.publicationYear) payload.publicationYear = null;
    if (!payload.publisher?.trim()) payload.publisher = null;
    if (!this.hasOrganizers || (payload.organizerIds ?? []).length === 0) payload.organizerIds = null;

    let request$;
    if (this.isEditMode && this.comicId) {
      const changedBook = this.selectedBook && this.selectedBook.id !== this.originalBookId;
      const dto: UpdateComicDto = {
        ...payload,
        bookId: changedBook ? this.selectedBook!.id : null,
        removeFromBook: !!this.originalBookId && !this.selectedBook
      };
      request$ = this.comicService.update(this.comicId, dto);
    } else {
      request$ = this.comicService.create({ ...payload, bookId: this.selectedBook?.id ?? null });
    }
    const successText = this.isEditMode ? 'HQ atualizada com sucesso!' : 'HQ cadastrada com sucesso!';

    request$.subscribe({
      next: (result) => {
        if (result.valid) {
          this.successMessage = successText;
          setTimeout(() => this.router.navigate(['/comics']), 1500);
        } else {
          this.errorMessage = result.messages?.join(', ') || 'Erro ao salvar HQ.';
        }
        this.submitting = false;
      },
      error: (err) => {
        this.errorMessage = err.error?.messages?.join(', ') || 'Erro de conexão com o servidor.';
        this.submitting = false;
      }
    });
  }
}

interface BookOption {
  id: string;
  title: string;
}
