import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Assunto } from '../models/assunto';

@Injectable({
  providedIn: 'root',
})
export class AssuntoService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5169/api/Assunto';

  getAssuntos(): Observable<Assunto[]> {
    return this.http.get<Assunto[]>(this.apiUrl);
  }

  getAssunto(id: number): Observable<Assunto> {
    return this.http.get<Assunto>(`${this.apiUrl}/${id}`);
  }

  adicionar(autor: Assunto): Observable<Assunto> {
    return this.http.post<Assunto>(this.apiUrl, autor);
  }

  atualizar(id: number, autor: Assunto): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, autor);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
