import { PedidoStatus } from '../enums/pedido-status.enum';
import { Produto } from './produto.model';

export interface Pedido {
  readonly id: string;
  readonly status: PedidoStatus;
  readonly produtos: readonly Produto[];
}
