import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NavMenu } from './components/nav-menu/nav-menu'; // Ajuste o caminho se necessário

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavMenu],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('CadastroLivros-Web');
}
