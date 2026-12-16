import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Pedido } from '../../models/pedido.model';
import { PedidoStatusComponent } from '../pedido-status/pedido-status.component';

import { MatTableModule } from '@angular/material/table';

@Component({
  selector: 'app-pedido-table',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatTableModule, MatIconModule, MatButtonModule, PedidoStatusComponent],
  templateUrl: './pedido-table.component.html',
  styleUrl: './pedido-table.component.scss',
})
export class PedidoTableComponent {
  readonly colunas = ['id', 'quantidade', 'status', 'acoes'];
  readonly pedidos = input.required<Pedido[]>();
  readonly visualizar = output<string>();
}
