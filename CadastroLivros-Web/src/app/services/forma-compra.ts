import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { FormaCompra } from '../models/formaCompra';

@Injectable({
  providedIn: 'root',
})
export class FormaCompraService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5169/api/FormaCompra';

  getFormasCompras(): Observable<FormaCompra[]> {
    return this.http.get<FormaCompra[]>(this.apiUrl);
  }

  getFormaCompra(id: number): Observable<FormaCompra> {
    return this.http.get<FormaCompra>(`${this.apiUrl}/${id}`);
  }

  adicionar(formaCompra: FormaCompra): Observable<FormaCompra> {
    return this.http.post<FormaCompra>(this.apiUrl, formaCompra);
  }

  atualizar(id: number, formaCompra: FormaCompra): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, formaCompra);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
