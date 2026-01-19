import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormaCompraService } from '../../services/forma-compra';
import { FormaCompra } from '../../models/formaCompra';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-forma-compra-lista',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './forma-compra-lista.html',
  styleUrl: './forma-compra-lista.css',
})
export class FormaCompraLista implements OnInit {
  private formaCompraService = inject(FormaCompraService);
  formasCompras = signal<FormaCompra[]>([]);

  carregando = signal(true);

  ngOnInit(): void {
    this.carregarFormasCompras();
  }

  carregarFormasCompras(): void {
    this.carregando.set(true);

    this.formaCompraService.getFormasCompras().subscribe({
      next: (dados) => {
        this.formasCompras.set(dados);
        this.carregando.set(false);
      },
      error: (err) => {
        (console.error('Erro ao carregar formas de compras. Erro:', err),
          this.carregando.set(false));
      },
    });
  }

  excluir(id: number, descricao: string) {
    if (confirm(`Tem certeza que deseja excluir a forma de compra ${descricao} ?`)) {
      this.formaCompraService.excluir(id).subscribe({
        next: () => {
          alert('Forma de compra excluída com sucesso!');
          this.carregarFormasCompras();
        },
        error: (err) => {
          alert(err.error?.message || 'Erro ao excluir forma de compra.');
        },
      });
    }
  }
}
