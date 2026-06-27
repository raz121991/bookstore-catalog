import { Routes } from '@angular/router';
import { BookListComponent } from './books/book-list.component';
import { BookFormComponent } from './books/book-form.component';
import { ReportComponent } from './report/report.component';

export const routes: Routes = [
  { path: '', component: BookListComponent, title: 'Books' },
  { path: 'books/new', component: BookFormComponent, title: 'Add book' },
  { path: 'books/:isbn/edit', component: BookFormComponent, title: 'Edit book' },
  { path: 'report', component: ReportComponent, title: 'Report' },
  { path: '**', redirectTo: '' },
];
