import { Routes } from '@angular/router';
import { PedidoFacade } from './facades/pedido.facade';

export const routes: Routes = [
  {
    path: '',
    providers: [PedidoFacade],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./pages/pedido-list/pedido-list.component').then((m) => m.PedidoListComponent),
      },
      {
        path: ':id',
        loadComponent: () =>
          import('./pages/pedido-details/pedido-details.component').then(
            (m) => m.PedidoDetailsComponent,
          ),
      },
    ],
  },
];
