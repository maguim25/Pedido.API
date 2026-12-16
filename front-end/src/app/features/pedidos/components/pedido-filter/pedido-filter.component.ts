import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Filtro, PedidoStatus } from '../../enums/pedido-status.enum';

import { MatButtonToggleModule } from '@angular/material/button-toggle';

@Component({
  selector: 'app-pedido-filter',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatButtonToggleModule],
  templateUrl: './pedido-filter.component.html',
  styleUrl: './pedido-filter.component.scss',
})
export class PedidoFilterComponent {
  readonly atual = input<Filtro | null>('Todos');
  readonly alterado = output<Filtro>();
  readonly opcoes: Filtro[] = ['Todos', PedidoStatus.Aberto, PedidoStatus.Fechado];
  readonly ocupado = input(false);
}
