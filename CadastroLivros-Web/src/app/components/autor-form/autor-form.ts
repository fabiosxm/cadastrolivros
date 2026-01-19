import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { AutorService } from '../../services/autor';

@Component({
  selector: 'app-autor-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './autor-form.html',
  styleUrl: './autor-form.css',
})
export class AutorForm implements OnInit {
  private autorService = inject(AutorService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  nome = signal('');
  idEdicao = signal<number | null>(null);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.idEdicao.set(+id);
      this.autorService.getAutor(+id).subscribe({
        next: (autor) => {
          this.nome.set(autor.nome);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao carregar autor.');
        },
      });
    }
  }

  salvar() {
    if (!this.nome().trim()) return;

    const dados = { codAu: this.idEdicao() ?? 0, nome: this.nome() };

    if (this.idEdicao()) {
      this.autorService.atualizar(this.idEdicao()!, dados).subscribe({
        next: () => {
          alert('Autor atualizado!');
          this.router.navigate(['/autores']);
        },
      });
    } else {
      const novoAutor = { codAu: 0, nome: this.nome() };

      this.autorService.adicionar(novoAutor).subscribe({
        next: () => {
          alert('Autor cadastrado com sucesso!');
          this.router.navigate(['/autores']);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao salvar: Verifique se a API .NET está rodando e o CORS configurado.');
        },
      });
    }
  }
}
