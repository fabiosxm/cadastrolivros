import { Autor } from './autor';
import { Assunto } from './assunto';
import { LivroPreco } from './livroPreco';

export interface Livro {
  codl: number;
  titulo: string;
  editora: string;
  edicao: number;
  anoPublicacao: string;

  // Vetores de objetos
  autores?: Autor[];
  assuntos?: Assunto[];
  precos?: LivroPreco[];

  // Vetores de IDs para envio
  autoresIds?: number[];
  assuntosIds?: number[];
}
