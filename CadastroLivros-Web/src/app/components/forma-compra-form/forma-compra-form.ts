import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { FormaCompraService } from '../../services/forma-compra';

@Component({
  selector: 'app-forma-compra-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './forma-compra-form.html',
  styleUrl: './forma-compra-form.css',
})
export class FormaCompraForm {
  private fcService = inject(FormaCompraService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  descricao = signal('');
  idEdicao = signal<number | null>(null);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.idEdicao.set(+id);
      this.fcService.getFormaCompra(+id).subscribe({
        next: (formaCompra) => {
          this.descricao.set(formaCompra.descricao);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao carregar forma de compra.');
        },
      });
    }
  }

  salvar() {
    if (!this.descricao().trim()) return;

    const dados = { codFc: this.idEdicao() ?? 0, descricao: this.descricao() };

    if (this.idEdicao()) {
      this.fcService.atualizar(this.idEdicao()!, dados).subscribe({
        next: () => {
          alert('Forma de compra atualizada!');
          this.router.navigate(['/formas-compras']);
        },
      });
    } else {
      const novaFormaCompra = { codFc: 0, descricao: this.descricao() };

      this.fcService.adicionar(novaFormaCompra).subscribe({
        next: () => {
          alert('Forma de compra cadastrada com sucesso!');
          this.router.navigate(['/formas-compras']);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao salvar: Verifique se a API .NET está rodando e o CORS configurado.');
        },
      });
    }
  }
}
