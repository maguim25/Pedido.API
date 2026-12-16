import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Router } from '@angular/router';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { PedidoFilterComponent } from '../../components/pedido-filter/pedido-filter.component';
import { PedidoTableComponent } from '../../components/pedido-table/pedido-table.component';
import { PedidoFacade } from '../../facades/pedido.facade';

import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-pedido-list',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    MatCardModule,
    MatProgressBarModule,
    MatIconModule,
    MatButtonModule,
    AsyncPipe,
    LoadingComponent,
    EmptyStateComponent,
    PedidoTableComponent,
    PedidoFilterComponent,
  ],
  templateUrl: './pedido-list.component.html',
  styleUrl: './pedido-list.component.scss',
})
export class PedidoListComponent {
  readonly estado = inject(PedidoFacade);
  private router = inject(Router);
  constructor() {
    this.estado.listar();
  }

  abrir(id: string): void {
    void this.router.navigate(['/pedidos', id]);
  }

  iniciar(): void {
    this.estado.iniciar((p) => {
      if (p.id) this.abrir(p.id);
    });
  }
}
