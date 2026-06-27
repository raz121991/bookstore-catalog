// Mirrors the API contract. The same shape is used for reads and for the
// create/update payloads, so a single type keeps the client consistent.
export interface Book {
  isbn: string;
  title: string;
  language: string | null;
  authors: string[];
  category: string | null;
  cover: string | null;
  year: number;
  price: number;
}
