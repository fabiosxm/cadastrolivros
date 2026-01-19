import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule, ActivatedRoute } from '@angular/router';
import { LivroService } from '../../services/livro';
import { AutorService } from '../../services/autor';
import { AssuntoService } from '../../services/assunto';
import { FormaCompraService } from '../../services/forma-compra';
import { Autor } from '../../models/autor';
import { Assunto } from '../../models/assunto';
import { FormaCompra } from '../../models/formaCompra';
import { LivroPreco } from '../../models/livroPreco';

@Component({
  selector: 'app-livro-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './livro-form.html',
  styleUrl: './livro-form.css',
})
export class LivroForm implements OnInit {
  private livroService = inject(LivroService);
  private autorService = inject(AutorService);
  private assuntoService = inject(AssuntoService);
  private formaCompraService = inject(FormaCompraService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  listaAutores = signal<Autor[]>([]);
  listaAssuntos = signal<Assunto[]>([]);
  listaFormasCompras = signal<FormaCompra[]>([]);

  titulo = signal('');
  editora = signal('');
  edicao = signal(1);
  anoPublicacao = signal('');
  idEdicao = signal<number | null>(null);

  autoresSelecionados = signal<number[]>([]);
  assuntosSelecionados = signal<number[]>([]);
  formasPrecosSelecionados = signal<LivroPreco[]>([]);

  ngOnInit() {
    // Carrega as opções assim que o componente inicia
    this.autorService.getAutores().subscribe((dados) => this.listaAutores.set(dados));
    this.assuntoService.getAssuntos().subscribe((dados) => this.listaAssuntos.set(dados));
    this.formaCompraService
      .getFormasCompras()
      .subscribe((dados) => this.listaFormasCompras.set(dados));

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.idEdicao.set(+id);
      this.livroService.getLivro(+id).subscribe({
        next: (livro) => {
          console.log(livro);
          this.titulo.set(livro.titulo);
          this.editora.set(livro.editora);
          this.edicao.set(livro.edicao);
          this.anoPublicacao.set(livro.anoPublicacao);
          if (livro.autoresIds) this.autoresSelecionados.set(livro.autoresIds);
          if (livro.assuntosIds) this.assuntosSelecionados.set(livro.assuntosIds);
          if (livro.precos) this.formasPrecosSelecionados.set(livro.precos);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao carregar livro.');
        },
      });
    }
  }

  salvar() {
    const dados = {
      codl: this.idEdicao() ?? 0,
      titulo: this.titulo(),
      editora: this.editora(),
      edicao: this.edicao(),
      anoPublicacao: this.anoPublicacao(),
      autoresIds: this.autoresSelecionados(),
      assuntosIds: this.assuntosSelecionados(),
      precos: this.formasPrecosSelecionados(),
    };

    if (this.idEdicao()) {
      this.livroService.atualizar(this.idEdicao()!, dados).subscribe({
        next: () => {
          alert('Livro atualizado!');
          this.router.navigate(['/livros']);
        },
      });
    } else {
      const novoLivro = {
        codl: 0,
        titulo: this.titulo(),
        editora: this.editora(),
        edicao: this.edicao(),
        anoPublicacao: this.anoPublicacao(),
        autoresIds: this.autoresSelecionados(),
        assuntosIds: this.assuntosSelecionados(),
        precos: this.formasPrecosSelecionados(),
      };

      this.livroService.adicionar(novoLivro).subscribe({
        next: () => {
          alert('Livro cadastrado com sucesso!');
          this.router.navigate(['/livros']);
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao salvar livro: ' + err.message);
        },
      });
    }
  }

  adicionarForma(id: string, preco: number) {
    const valorNumerico = preco;
    const formaId = parseInt(id);

    if (isNaN(valorNumerico) || valorNumerico <= 0) {
      alert('Por favor, insira um preço válido maior que zero.');
      return;
    }

    const forma = this.listaFormasCompras().find((f) => f.codFc === formaId);

    // Verifica se já não adicionou essa mesma forma de compra
    const jaExiste = this.formasPrecosSelecionados().some((f) => f.codFc === formaId);

    if (forma && !jaExiste) {
      this.formasPrecosSelecionados.update((lista) => [
        ...lista,
        {
          codFc: forma.codFc,
          preco: valorNumerico,
          formaCompra: forma,
        },
      ]);
    } else if (jaExiste) {
      alert('Esta forma de compra já foi adicionada para este livro.');
    }
  }

  removerForma(index: number) {
    this.formasPrecosSelecionados.update((lista) => lista.filter((_, i) => i !== index));
  }
}
