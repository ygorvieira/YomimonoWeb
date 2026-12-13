export type ComicSource = 'Standalone' | 'Book';

/** HQ do catálogo: avulsa (Standalone) ou contida em um encadernado (Book), herdando dele o que não tiver. */
export interface Comic {
  id: string;
  name: string;
  number: number;
  source: ComicSource;
  bookId?: string | null;
  bookTitle?: string | null;
  authorIds: string[];
  authorNames: string[];
  organizerIds: string[];
  organizerNames: string[];
  publicationYear?: number | null;
  publisher?: string | null;
  genreIds: string[];
  genreNames: string[];
  description?: string | null;
  pageCount?: number | null;
  coverUrl?: string | null;
  readingStatus?: string | null;
  isLiked: boolean;
  isDigital: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CreateComicDto {
  name: string;
  number: number;
  authorIds: string[];
  publicationYear?: number | null;
  publisher?: string | null;
  genreIds: string[];
  description?: string | null;
  pageCount?: number | null;
  coverUrl?: string | null;
  readingStatus?: string | null;
  isLiked: boolean;
  organizerIds?: string[] | null;
  isDigital?: boolean;
  /** Livro (encadernado) ao qual a HQ pertence; campos vazios herdam dele. */
  bookId?: string | null;
}

export interface UpdateComicDto {
  name?: string | null;
  number?: number | null;
  authorIds?: string[] | null;
  publicationYear?: number | null;
  publisher?: string | null;
  genreIds?: string[] | null;
  description?: string | null;
  pageCount?: number | null;
  coverUrl?: string | null;
  readingStatus?: string | null;
  isLiked?: boolean | null;
  organizerIds?: string[] | null;
  isDigital?: boolean | null;
  /** Associa a HQ a este livro (ou troca de livro). */
  bookId?: string | null;
  /** Desvincula a HQ do livro, que passa a ser avulsa. */
  removeFromBook?: boolean;
}

export interface UpdateComicStatusDto {
  readingStatus?: string | null;
  isLiked?: boolean | null;
}
