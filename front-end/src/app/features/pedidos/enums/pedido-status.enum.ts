export enum PedidoStatus {
  Aberto = 'Aberto',
  Fechado = 'Fechado',
}
export type Filtro = PedidoStatus | 'Todos';
