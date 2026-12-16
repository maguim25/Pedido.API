import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Produto } from '../../models/produto.model';

import { MatTableModule } from '@angular/material/table';

@Component({
  selector: 'app-produto-table',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatTableModule, MatIconModule, MatButtonModule],
  templateUrl: './produto-table.component.html',
  styleUrl: './produto-table.component.scss',
})
export class ProdutoTableComponent {
  readonly colunas = ['id', 'descricao', 'acoes'];
  readonly produtos = input.required<readonly Produto[]>();
  readonly bloqueado = input(false);
  readonly remover = output<string>();
}
