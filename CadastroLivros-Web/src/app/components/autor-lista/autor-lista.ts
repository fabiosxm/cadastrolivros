import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AutorService } from '../../services/autor';
import { Autor } from '../../models/autor';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-autor-lista',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './autor-lista.html',
  styleUrl: './autor-lista.css',
})
export class AutorLista implements OnInit {
  private autorService = inject(AutorService);
  autores = signal<Autor[]>([]);

  carregando = signal(true);

  ngOnInit(): void {
    this.carregarAutores();
  }

  carregarAutores(): void {
    this.carregando.set(true);

    this.autorService.getAutores().subscribe({
      next: (dados) => {
        this.autores.set(dados);
        this.carregando.set(false);
      },
      error: (err) => {
        (console.error('Erro ao carregar autores:', err), this.carregando.set(false));
      },
    });
  }

  excluir(id: number, nome: string) {
    if (confirm(`Tem certeza que deseja excluir o autor ${nome} ?`)) {
      this.autorService.excluir(id).subscribe({
        next: () => {
          alert('Autor excluído com sucesso!');
          this.carregarAutores();
        },
        error: (err) => {
          alert(err.error?.message || 'Erro ao excluir autor.');
        },
      });
    }
  }
}
