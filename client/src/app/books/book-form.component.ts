import { Component, OnInit, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import {
  FormArray,
  FormControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Book } from '../models/book';
import { BookService } from '../services/book.service';

@Component({
  selector: 'app-book-form',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <h2>{{ isEdit() ? 'Edit book' : 'Add book' }}</h2>

    <form [formGroup]="form" (ngSubmit)="submit()" class="book-form">
      <label>
        ISBN
        <input formControlName="isbn" inputmode="numeric" placeholder="13 digits" />
        @if (invalid('isbn')) {
          <small class="error">Enter exactly 13 digits.</small>
        }
      </label>

      <label>
        Title
        <input formControlName="title" />
        @if (invalid('title')) {
          <small class="error">Title is required.</small>
        }
      </label>

      <fieldset formArrayName="authors">
        <legend>Author(s)</legend>
        @for (author of authors.controls; track $index) {
          <div class="author-row">
            <input [formControlName]="$index" />
            <button type="button" (click)="removeAuthor($index)" [disabled]="authors.length === 1">
              Remove
            </button>
          </div>
        }
        <button type="button" class="link" (click)="addAuthor()">Add author</button>
        @if (authors.invalid && authors.touched) {
          <small class="error">Each author must be filled in.</small>
        }
      </fieldset>

      <div class="grid">
        <label>
          Category
          <input formControlName="category" />
          @if (invalid('category')) {
            <small class="error">Category is required.</small>
          }
        </label>

        <label>
          Cover (optional)
          <input formControlName="cover" />
        </label>

        <label>
          Language (optional)
          <input formControlName="language" placeholder="e.g. en" />
        </label>

        <label>
          Year
          <input type="number" formControlName="year" />
          @if (invalid('year')) {
            <small class="error">Year must be between 1450 and 2100.</small>
          }
        </label>

        <label>
          Price
          <input type="number" step="0.01" formControlName="price" />
          @if (invalid('price')) {
            <small class="error">Price must be between 0 and 100000.</small>
          }
        </label>
      </div>

      @if (submitError()) {
        <p class="error">{{ submitError() }}</p>
      }

      <div class="form-actions">
        <button type="submit" class="button" [disabled]="saving()">
          {{ saving() ? 'Saving…' : 'Save' }}
        </button>
        <a class="button-secondary" routerLink="/">Cancel</a>
      </div>
    </form>
  `,
})
export class BookFormComponent implements OnInit {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly service = inject(BookService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly isEdit = signal(false);
  protected readonly saving = signal(false);
  protected readonly submitError = signal<string | null>(null);

  protected readonly form = this.fb.group({
    isbn: this.fb.control('', [Validators.required, Validators.pattern(/^\d{13}$/)]),
    title: this.fb.control('', Validators.required),
    language: this.fb.control(''),
    authors: this.fb.array<FormControl<string>>([this.newAuthor()]),
    category: this.fb.control('', Validators.required),
    cover: this.fb.control(''),
    year: this.fb.control(2000, [Validators.required, Validators.min(1450), Validators.max(2100)]),
    price: this.fb.control(0, [Validators.required, Validators.min(0), Validators.max(100000)]),
  });

  get authors(): FormArray<FormControl<string>> {
    return this.form.controls.authors;
  }

  ngOnInit(): void {
    const isbn = this.route.snapshot.paramMap.get('isbn');
    if (!isbn) {
      return;
    }

    this.isEdit.set(true);
    // The ISBN is the identity and cannot change once a book exists.
    this.form.controls.isbn.disable();
    this.service.getBook(isbn).subscribe({
      next: (book) => this.populate(book),
      error: () => this.submitError.set('Could not load the book.'),
    });
  }

  protected addAuthor(): void {
    this.authors.push(this.newAuthor());
  }

  protected removeAuthor(index: number): void {
    if (this.authors.length > 1) {
      this.authors.removeAt(index);
    }
  }

  protected invalid(control: keyof typeof this.form.controls): boolean {
    const field = this.form.controls[control];
    return field.invalid && field.touched;
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const book: Book = {
      isbn: value.isbn,
      title: value.title.trim(),
      language: value.language.trim() || null,
      authors: value.authors.map((author) => author.trim()).filter((author) => author.length > 0),
      category: value.category.trim(),
      cover: value.cover.trim() || null,
      year: value.year,
      price: value.price,
    };

    this.saving.set(true);
    this.submitError.set(null);
    const request = this.isEdit()
      ? this.service.updateBook(book.isbn, book)
      : this.service.addBook(book);

    request.subscribe({
      next: () => this.router.navigate(['/']),
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        this.submitError.set(this.describe(error));
      },
    });
  }

  private populate(book: Book): void {
    this.setAuthors(book.authors);
    this.form.patchValue({
      isbn: book.isbn,
      title: book.title,
      language: book.language ?? '',
      category: book.category ?? '',
      cover: book.cover ?? '',
      year: book.year,
      price: book.price,
    });
  }

  private setAuthors(authors: string[]): void {
    this.authors.clear();
    const values = authors.length > 0 ? authors : [''];
    values.forEach((author) => this.authors.push(this.newAuthor(author)));
  }

  private newAuthor(value = ''): FormControl<string> {
    return this.fb.control(value, Validators.required);
  }

  private describe(error: HttpErrorResponse): string {
    const problem = error.error;
    return problem?.detail ?? problem?.title ?? 'Could not save the book.';
  }
}
