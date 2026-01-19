import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssuntoService } from '../../services/assunto';
import { Assunto } from '../../models/assunto';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-assunto-lista',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './assunto-lista.html',
  styleUrl: './assunto-lista.css',
})
export class AssuntoLista implements OnInit {
  private assuntoService = inject(AssuntoService);
  assuntos = signal<Assunto[]>([]);

  carregando = signal(true);

  ngOnInit(): void {
    this.carregarAssuntos();
  }

  carregarAssuntos(): void {
    this.carregando.set(true);

    this.assuntoService.getAssuntos().subscribe({
      next: (dados) => {
        this.assuntos.set(dados);
        this.carregando.set(false);
      },
      error: (err) => {
        console.error('Erro ao carregar assuntos:', err);
        this.carregando.set(false);
      },
    });
  }

  excluir(id: number, descricao: string) {
    if (confirm(`Tem certeza que deseja excluir o assunto ${descricao} ?`)) {
      this.assuntoService.excluir(id).subscribe({
        next: () => {
          alert('Assunto excluído com sucesso!');
          this.carregarAssuntos();
        },
        error: (err) => {
          alert(err.error?.message || 'Erro ao excluir assunto.');
        },
      });
    }
  }
}
