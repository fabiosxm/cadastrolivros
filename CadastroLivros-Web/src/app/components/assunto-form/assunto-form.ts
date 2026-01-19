import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { AssuntoService } from '../../services/assunto';

@Component({
  selector: 'app-assunto-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './assunto-form.html',
  styleUrl: './assunto-form.css',
})
export class AssuntoForm {
  private assuntoService = inject(AssuntoService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  descricao = signal('');
  idEdicao = signal<number | null>(null);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.idEdicao.set(+id);
      this.assuntoService.getAssunto(+id).subscribe({
        next: (assunto) => {
          this.descricao.set(assunto.descricao);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao carregar assunto.');
        },
      });
    }
  }

  salvar() {
    if (!this.descricao().trim()) return;

    const dados = { codAs: this.idEdicao() ?? 0, descricao: this.descricao() };

    if (this.idEdicao()) {
      this.assuntoService.atualizar(this.idEdicao()!, dados).subscribe({
        next: () => {
          alert('Assunto atualizado!');
          this.router.navigate(['/assuntos']);
        },
      });
    } else {
      const novoAssunto = { codAs: 0, descricao: this.descricao() };

      this.assuntoService.adicionar(novoAssunto).subscribe({
        next: () => {
          alert('Assunto cadastrado com sucesso!');
          this.router.navigate(['/assuntos']);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao salvar: Verifique se a API .NET está rodando e o CORS configurado.');
        },
      });
    }
  }
}
