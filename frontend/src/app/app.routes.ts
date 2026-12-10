import { Routes } from '@angular/router';
import { BookListComponent } from './components/book-list/book-list.component';
import { ReportComponent } from './components/report/report.component';
import { BookDetailComponent } from './components/book-detail/book-detail.component';
import { BookFormComponent } from './components/book-form/book-form.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { AuthorListComponent } from './components/author-list/author-list.component';
import { AuthorFormComponent } from './components/author-form/author-form.component';
import { GenreListComponent } from './components/genre-list/genre-list.component';
import { GenreFormComponent } from './components/genre-form/genre-form.component';
import { ComicListComponent } from './components/comic-list/comic-list.component';
import { ComicFormComponent } from './components/comic-form/comic-form.component';
import { authGuard } from './guards/auth.guard';
import { adminGuard } from './guards/admin.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/books', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'books', component: BookListComponent, canActivate: [authGuard] },
  { path: 'books/new', component: BookFormComponent, canActivate: [authGuard] },
  { path: 'books/:id', component: BookDetailComponent, canActivate: [authGuard] },
  { path: 'books/:id/edit', component: BookFormComponent, canActivate: [authGuard] },
  { path: 'comics', component: ComicListComponent, canActivate: [authGuard] },
  { path: 'comics/new', component: ComicFormComponent, canActivate: [authGuard] },
  { path: 'comics/:id/edit', component: ComicFormComponent, canActivate: [authGuard] },
  { path: 'authors', component: AuthorListComponent, canActivate: [authGuard] },
  { path: 'authors/new', component: AuthorFormComponent, canActivate: [adminGuard] },
  { path: 'authors/:id/edit', component: AuthorFormComponent, canActivate: [adminGuard] },
  { path: 'genres', component: GenreListComponent, canActivate: [authGuard] },
  { path: 'genres/new', component: GenreFormComponent, canActivate: [adminGuard] },
  { path: 'genres/:id/edit', component: GenreFormComponent, canActivate: [adminGuard] },
  { path: 'reports', component: ReportComponent, canActivate: [authGuard] }
];
