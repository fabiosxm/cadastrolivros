import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe, CurrencyPipe } from '@angular/common';
import { LivroService } from '../../services/livro';
import { Autor } from '../../models/autor';

@Component({
  selector: 'app-livro-relatorio',
  standalone: true,
  imports: [CommonModule, DatePipe, CurrencyPipe],
  providers: [CurrencyPipe],
  templateUrl: './livro-relatorio.html',
  styleUrl: './livro-relatorio.css',
})
export class LivroRelatorio implements OnInit {
  private livroService = inject(LivroService);

  // Signal para armazenar os dados hierárquicos (Autor > Livro > Preços)
  dadosRelatorio = signal<Autor[]>([]);
  carregando = signal(true);
  today: Date = new Date();

  ngOnInit(): void {
    this.carregando.set(true);

    this.livroService.getDadosRelatorio().subscribe({
      next: (res) => {
        console.log(res);
        this.dadosRelatorio.set(res);
        this.carregando.set(false);
      },
      error: () => {
        alert('Erro ao carregar dados do relatório.');
        this.carregando.set(false);
      },
    });
  }

  exportarPdf() {
    this.livroService.exportarQuestPdf().subscribe((blob) => {
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = 'Relatorio_Acervo.pdf';
      link.click();
    });
  }
}
