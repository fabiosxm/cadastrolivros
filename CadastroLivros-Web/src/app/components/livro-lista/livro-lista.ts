import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { LivroService } from '../../services/livro';
import { Livro } from '../../models/livro';

@Component({
  selector: 'app-livro-lista',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './livro-lista.html',
})
export class LivroLista implements OnInit {
  private livroService = inject(LivroService);

  livros = signal<Livro[]>([]);
  carregando = signal(true);

  ngOnInit() {
    this.carregarLivros();
  }

  carregarLivros() {
    this.carregando.set(true);

    this.livroService.getLivros().subscribe({
      next: (dados) => {
        console.log(dados);
        this.livros.set(dados);
        this.carregando.set(false);
      },
      error: (err) => {
        (console.error('Erro ao carregar livros:', err), this.carregando.set(false));
      },
    });
  }

  excluir(id: number, titulo: string) {
    if (confirm(`Tem certeza que deseja excluir o livro ${id + ' - ' + titulo} ?`)) {
      this.livroService.excluir(id).subscribe({
        next: () => {
          alert('Livro excluído com sucesso!');
          this.carregarLivros();
        },
        error: (err) => {
          alert(err.error?.message || 'Erro ao excluir livro.');
        },
      });
    }
  }
}
