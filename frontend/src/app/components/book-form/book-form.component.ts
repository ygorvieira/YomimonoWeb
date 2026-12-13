import { Component, OnInit, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { BookService } from '../../services/book.service';
import { AuthorService } from '../../services/author.service';
import { GenreService } from '../../services/genre.service';
import { AuthService } from '../../services/auth.service';
import { BookEditionDto, CreateBookDto, UpdateBookDto } from '../../models/book.model';
import { Author } from '../../models/author.model';
import { Genre } from '../../models/genre.model';

@Component({
  selector: 'app-book-form',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './book-form.component.html'
})
export class BookFormComponent implements OnInit {
  isEditMode = false;
  bookId: string | null = null;
  loading = false;
  submitting = false;
  errorMessage = '';
  successMessage = '';
  authors: Author[] = [];
  genres: Genre[] = [];
  /** Só o admin pode criar autores (spec 005). */
  isAdmin = false;

  model: CreateBookDto = {
    title: '',
    subtitle: null,
    volume: null,
    authorIds: [],
    publicationYear: new Date().getFullYear(),
    publisher: '',
    genreIds: [],
    description: null,
    pageCount: 0,
    coverUrl: null,
    readingStatus: null,
    isLiked: false,
    organizerIds: [],
    isTradePaperback: false,
    editions: [],
    isDigital: false
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private bookService: BookService,
    private authorService: AuthorService,
    private genreService: GenreService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.isAdmin = this.authService.isAdmin();
    this.loadAuthors();
    this.loadGenres();
    this.bookId = this.route.snapshot.paramMap.get('id');
    if (this.bookId) {
      this.isEditMode = true;
      this.loadBook(this.bookId);
    }
  }

  loadAuthors(): void {
    this.authorService.getAll().subscribe({
      next: (result) => { if (result.valid) this.authors = result.data; },
      error: (err) => this.errorMessage = err.error?.messages?.join(', ') || 'Erro ao carregar autores.'
    });
  }

  loadGenres(): void {
    this.genreService.getAll().subscribe({
      next: (result) => { if (result.valid) this.genres = result.data; },
      error: (err) => this.errorMessage = err.error?.messages?.join(', ') || 'Erro ao carregar gêneros.'
    });
  }

  loadBook(id: string): void {
    this.loading = true;
    this.bookService.getById(id).subscribe({
      next: (result) => {
        if (result.valid) {
          const book = result.data;
          this.model = {
            title: book.title,
            subtitle: book.subtitle ?? null,
            volume: book.volume ?? null,
            authorIds: book.authorIds,
            publicationYear: book.publicationYear,
            publisher: book.publisher,
            genreIds: book.genreIds,
            description: book.description,
            pageCount: book.pageCount,
            coverUrl: book.coverUrl,
            readingStatus: book.readingStatus,
            isLiked: book.isLiked,
            organizerIds: book.organizerIds,
            isTradePaperback: book.isTradePaperback,
            editions: book.editions,
            isDigital: book.isDigital
          };
          this.hasOrganizers = (book.organizerIds?.length ?? 0) > 0;
        } else {
          this.errorMessage = result.messages?.join(', ') || 'Livro não encontrado.';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = err.error?.messages?.join(', ') || 'Erro de conexão com o servidor.';
        this.loading = false;
      }
    });
  }

  authorDropdownOpen = false;
  organizerDropdownOpen = false;
  hasOrganizers = false;
  genreDropdownOpen = false;
  authorSearchTerm = '';
  organizerSearchTerm = '';
  genreSearchTerm = '';
  newAuthorName = '';
  editionInput = '';
  editionNumberInput: number | null = null;

  get filteredAuthors(): Author[] {
    if (!this.authorSearchTerm.trim()) return this.authors;
    const term = this.authorSearchTerm.toLowerCase();
    return this.authors.filter(a => a.name.toLowerCase().includes(term));
  }

  get filteredOrganizers(): Author[] {
    if (!this.organizerSearchTerm.trim()) return this.authors;
    const term = this.organizerSearchTerm.toLowerCase();
    return this.authors.filter(a => a.name.toLowerCase().includes(term));
  }

  get filteredGenres(): Genre[] {
    if (!this.genreSearchTerm.trim()) return this.genres;
    const term = this.genreSearchTerm.toLowerCase();
    return this.genres.filter(g => g.name.toLowerCase().includes(term));
  }

  get selectedAuthors(): Author[] {
    return this.authors.filter(a => this.model.authorIds.includes(a.id));
  }

  get selectedOrganizers(): Author[] {
    return this.authors.filter(a => (this.model.organizerIds ?? []).includes(a.id));
  }

  get selectedGenres(): Genre[] {
    return this.genres.filter(g => this.model.genreIds.includes(g.id));
  }

  @HostListener('document:click', ['$event'])
  closeDropdown(event: Event): void {
    const target = event.target as HTMLElement;
    if (this.authorDropdownOpen && !target.closest('.author-select')) {
      this.authorDropdownOpen = false;
    }
    if (this.organizerDropdownOpen && !target.closest('.organizer-select')) {
      this.organizerDropdownOpen = false;
    }
    if (this.genreDropdownOpen && !target.closest('.genre-select')) {
      this.genreDropdownOpen = false;
    }
  }

  toggleAuthor(authorId: string): void {
    const idx = this.model.authorIds.indexOf(authorId);
    if (idx >= 0) {
      this.model.authorIds.splice(idx, 1);
    } else {
      this.model.authorIds.push(authorId);
    }
  }

  removeAuthor(authorId: string): void {
    this.model.authorIds = this.model.authorIds.filter(id => id !== authorId);
  }

  toggleOrganizer(authorId: string): void {
    if (!this.model.organizerIds) this.model.organizerIds = [];
    const idx = this.model.organizerIds.indexOf(authorId);
    if (idx >= 0) {
      this.model.organizerIds.splice(idx, 1);
    } else {
      this.model.organizerIds.push(authorId);
    }
  }

  removeOrganizer(authorId: string): void {
    this.model.organizerIds = (this.model.organizerIds ?? []).filter(id => id !== authorId);
  }

  toggleGenre(genreId: string): void {
    const idx = this.model.genreIds.indexOf(genreId);
    if (idx >= 0) {
      this.model.genreIds.splice(idx, 1);
    } else {
      this.model.genreIds.push(genreId);
    }
  }

  addEdition(): void {
    const name = this.editionInput.trim();
    if (!name || this.editionNumberInput === null || this.editionNumberInput <= 0) return;
    if (!this.model.editions) this.model.editions = [];
    this.model.editions.push({ name, number: this.editionNumberInput });
    this.editionInput = '';
    this.editionNumberInput = null;
  }

  removeEdition(edition: BookEditionDto): void {
    this.model.editions = (this.model.editions ?? []).filter(
      e => e.name !== edition.name || e.number !== edition.number
    );
  }

  removeGenre(genreId: string): void {
    this.model.genreIds = this.model.genreIds.filter(id => id !== genreId);
  }

  selectedAuthorNames(): string {
    const names = this.authors.filter(a => this.model.authorIds.includes(a.id)).map(a => a.name);
    return names.length > 0 ? names.join(', ') : 'Selecionar autores';
  }

  selectedOrganizerNames(): string {
    const names = this.authors.filter(a => (this.model.organizerIds ?? []).includes(a.id)).map(a => a.name);
    return names.length > 0 ? names.join(', ') : 'Selecionar organizadores';
  }

  selectedGenreNames(): string {
    const names = this.genres.filter(g => this.model.genreIds.includes(g.id)).map(g => g.name);
    return names.length > 0 ? names.join(', ') : 'Selecionar gêneros';
  }

  addNewAuthor(): void {
    const name = this.newAuthorName.trim();
    if (!name || !this.isAdmin) return;
    this.authorService.create({ name }).subscribe({
      next: (result) => {
        if (result.valid) {
          this.authors.push(result.data);
          this.model.authorIds.push(result.data.id);
          this.newAuthorName = '';
        } else {
          this.errorMessage = result.messages?.join(', ') || 'Erro ao adicionar autor.';
        }
      },
      error: (err) => {
        this.errorMessage = err.error?.messages?.join(', ') || 'Erro de conexão.';
      }
    });
  }

  onSubmit(): void {
    this.submitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    const payload = { ...this.model };
    if (!payload.pageCount) payload.pageCount = null;
    if (payload.organizerIds && payload.organizerIds.length === 0) payload.organizerIds = null;

    if (this.isEditMode && this.bookId) {
      // Na edição, null mantém o valor atual: "" e 0 removem subtítulo e volume (spec 009).
      const dto: UpdateBookDto = {
        ...payload,
        subtitle: payload.subtitle?.trim() ?? '',
        volume: payload.volume || 0
      };
      this.bookService.update(this.bookId, dto).subscribe({
        next: (result) => {
          if (result.valid) {
            this.successMessage = 'Livro atualizado com sucesso!';
            setTimeout(() => this.router.navigate(['/books', this.bookId]), 1500);
          } else {
            this.errorMessage = result.messages?.join(', ') || 'Erro ao atualizar.';
          }
          this.submitting = false;
        },
        error: (err) => {
          this.errorMessage = err.error?.messages?.join(', ') || 'Erro de conexão com o servidor.';
          this.submitting = false;
        }
      });
    } else {
      payload.subtitle = payload.subtitle?.trim() || null;
      payload.volume = payload.volume || null;
      this.bookService.create(payload).subscribe({
        next: (result) => {
          if (result.valid) {
            this.successMessage = 'Livro cadastrado com sucesso!';
            setTimeout(() => this.router.navigate(['/books', result.data.id]), 1500);
          } else {
            this.errorMessage = result.messages?.join(', ') || 'Erro ao cadastrar.';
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
}
