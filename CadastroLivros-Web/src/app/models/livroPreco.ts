import { Livro } from './livro';
import { FormaCompra } from './formaCompra';

export interface LivroPreco {
  codL?: number;
  codFc: number;
  preco: number;

  formaCompra?: FormaCompra;
}
