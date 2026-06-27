import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Book } from '../models/book';
import { BookService } from '../services/book.service';

@Component({
  selector: 'app-book-list',
  imports: [RouterLink, DecimalPipe],
  template: `
    <div class="toolbar">
      <h2>Catalog</h2>
      <a class="button" routerLink="/books/new">Add book</a>
    </div>

    @if (loading()) {
      <p>Loading…</p>
    } @else if (error()) {
      <p class="error">{{ error() }}</p>
    } @else if (books().length === 0) {
      <p>No books in the catalog yet.</p>
    } @else {
      <table>
        <thead>
          <tr>
            <th>Title</th>
            <th>Author(s)</th>
            <th>Category</th>
            <th>Year</th>
            <th class="num">Price</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          @for (book of books(); track book.isbn) {
            <tr>
              <td>{{ book.title }}</td>
              <td>{{ book.authors.join(', ') }}</td>
              <td>{{ book.category }}</td>
              <td>{{ book.year }}</td>
              <td class="num">{{ book.price | number: '1.2-2' }}</td>
              <td class="actions">
                <a routerLink="/books/{{ book.isbn }}/edit">Edit</a>
                <button type="button" class="link-danger" (click)="remove(book)">Delete</button>
              </td>
            </tr>
          }
        </tbody>
      </table>
    }
  `,
})
export class BookListComponent implements OnInit {
  private readonly service = inject(BookService);

  protected readonly books = signal<Book[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  protected remove(book: Book): void {
    if (!confirm(`Delete "${book.title}"?`)) {
      return;
    }

    this.service.deleteBook(book.isbn).subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not delete the book.'),
    });
  }

  private load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.service.getBooks().subscribe({
      next: (books) => {
        this.books.set(books);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load books. Is the API running?');
        this.loading.set(false);
      },
    });
  }
}
