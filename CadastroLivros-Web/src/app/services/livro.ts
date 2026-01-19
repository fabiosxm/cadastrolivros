import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Livro } from '../models/livro';

@Injectable({
  providedIn: 'root',
})
export class LivroService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5169/api/Livro';

  getLivros(): Observable<Livro[]> {
    return this.http.get<Livro[]>(this.apiUrl);
  }

  getLivro(id: number): Observable<Livro> {
    return this.http.get<Livro>(`${this.apiUrl}/${id}`);
  }

  adicionar(livro: Livro): Observable<Livro> {
    return this.http.post<Livro>(this.apiUrl, livro);
  }

  atualizar(id: number, livro: Livro): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, livro);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  getDadosRelatorio(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/relatorio-dados`);
  }

  exportarQuestPdf(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/exportar-pdf`, {
      responseType: 'blob',
    });
  }
}
