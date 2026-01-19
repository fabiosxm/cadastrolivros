import { Livro } from './livro';

export interface Autor {
  codAu: number;
  nome: string;
  livros?: Livro[];
}
