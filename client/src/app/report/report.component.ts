import { Component, OnInit, inject, signal } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { BookService } from '../services/book.service';

@Component({
  selector: 'app-report',
  template: `
    <div class="toolbar">
      <h2>HTML report</h2>
    </div>

    @if (loading()) {
      <p>Loading…</p>
    } @else if (error()) {
      <p class="error">{{ error() }}</p>
    } @else {
      <!-- The report is a full HTML document from the API; an iframe keeps its
           styles isolated from the app. -->
      <iframe class="report-frame" [srcdoc]="html()" title="Catalog report"></iframe>
    }
  `,
  styles: [
    `
      .report-frame {
        width: 100%;
        height: 70vh;
        border: 1px solid #ccc;
        border-radius: 4px;
      }
    `,
  ],
})
export class ReportComponent implements OnInit {
  private readonly service = inject(BookService);
  private readonly sanitizer = inject(DomSanitizer);

  protected readonly html = signal<SafeHtml>('');
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.service.getReportHtml().subscribe({
      next: (markup) => {
        this.html.set(this.sanitizer.bypassSecurityTrustHtml(markup));
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load the report. Is the API running?');
        this.loading.set(false);
      },
    });
  }
}
