export interface BookEditionDto {
  name: string;
  number: number;
  /** Preserva a edição (e seus dados próprios de HQ) ao atualizar o livro. */
  id?: string | null;
}

export interface Book {
  id: string;
  title: string;
  subtitle?: string | null;
  volume?: number | null;
  authorIds: string[];
  authorNames: string[];
  organizerIds: string[];
  organizerNames: string[];
  publicationYear: number;
  publisher: string;
  genreIds: string[];
  genreNames: string[];
  description?: string | null;
  pageCount?: number | null;
  coverUrl?: string | null;
  readingStatus?: string | null;
  isLiked: boolean;
  reReadCount: number;
  isTradePaperback: boolean;
  editions: BookEditionDto[];
  isDigital: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CreateBookDto {
  title: string;
  subtitle?: string | null;
  volume?: number | null;
  authorIds: string[];
  publicationYear: number;
  publisher: string;
  genreIds: string[];
  description?: string | null;
  pageCount?: number | null;
  coverUrl?: string | null;
  readingStatus?: string | null;
  isLiked: boolean;
  organizerIds?: string[] | null;
  isTradePaperback?: boolean;
  editions?: BookEditionDto[] | null;
  isDigital?: boolean;
}

export interface UpdateBookDto {
  title?: string | null;
  subtitle?: string | null;
  volume?: number | null;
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
  isTradePaperback?: boolean | null;
  editions?: BookEditionDto[] | null;
  isDigital?: boolean | null;
}

export interface UpdateBookStatusDto {
  readingStatus?: string | null;
  isLiked?: boolean | null;
}

export interface Result<T> {
  valid: boolean;
  data: T;
  messages: string[];
  statusCode: number;
}
