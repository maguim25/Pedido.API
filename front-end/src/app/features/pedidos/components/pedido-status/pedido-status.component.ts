import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { PedidoStatus } from '../../enums/pedido-status.enum';

@Component({
  selector: 'app-pedido-status',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  templateUrl: './pedido-status.component.html',
  styleUrl: './pedido-status.component.scss',
})
export class PedidoStatusComponent {
  readonly status = input.required<PedidoStatus>();
}
