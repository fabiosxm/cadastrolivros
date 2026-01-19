import { Routes } from '@angular/router';
import { AutorLista } from './components/autor-lista/autor-lista';
import { AutorForm } from './components/autor-form/autor-form';
import { AssuntoLista } from './components/assunto-lista/assunto-lista';
import { AssuntoForm } from './components/assunto-form/assunto-form';
import { LivroForm } from './components/livro-form/livro-form';
import { LivroLista } from './components/livro-lista/livro-lista';
import { FormaCompraForm } from './components/forma-compra-form/forma-compra-form';
import { FormaCompraLista } from './components/forma-compra-lista/forma-compra-lista';
import { LivroRelatorio } from './components/livro-relatorio/livro-relatorio';

export const routes: Routes = [
  { path: '', redirectTo: 'autores', pathMatch: 'full' },
  { path: 'autores', component: AutorLista },
  { path: 'autores/novo', component: AutorForm },
  { path: 'autores/editar/:id', component: AutorForm },
  { path: 'assuntos', component: AssuntoLista },
  { path: 'assuntos/novo', component: AssuntoForm },
  { path: 'assuntos/editar/:id', component: AssuntoForm },
  { path: 'livros', component: LivroLista },
  { path: 'livros/novo', component: LivroForm },
  { path: 'livros/editar/:id', component: LivroForm },
  { path: 'formas-compras', component: FormaCompraLista },
  { path: 'formas-compras/novo', component: FormaCompraForm },
  { path: 'formas-compras/editar/:id', component: FormaCompraForm },
  { path: 'relatorio', component: LivroRelatorio },
];
