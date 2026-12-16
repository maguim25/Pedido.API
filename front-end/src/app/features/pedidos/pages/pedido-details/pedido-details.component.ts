import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { filter } from 'rxjs';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { PedidoStatusComponent } from '../../components/pedido-status/pedido-status.component';
import { ProdutoFormComponent } from '../../components/produto-form/produto-form.component';
import { ProdutoTableComponent } from '../../components/produto-table/produto-table.component';
import { PedidoFacade } from '../../facades/pedido.facade';

import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-pedido-details',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    MatCardModule,
    MatProgressBarModule,
    MatIconModule,
    MatButtonModule,
    AsyncPipe,
    LoadingComponent,
    EmptyStateComponent,
    RouterLink,
    PedidoStatusComponent,
    ProdutoFormComponent,
    ProdutoTableComponent,
  ],
  templateUrl: './pedido-details.component.html',
  styleUrl: './pedido-details.component.scss',
})
export class PedidoDetailsComponent {
  readonly estado = inject(PedidoFacade);
  private dialog = inject(MatDialog);
  private route = inject(ActivatedRoute);
  constructor() {
    this.route.paramMap
      .pipe(takeUntilDestroyed())
      .subscribe((params) => this.estado.selecionar(params.get('id')!));
  }

  recarregar(): void {
    this.estado.selecionar(this.route.snapshot.paramMap.get('id')!);
  }

  confirmar(id: string, produto?: string): void {
    this.dialog
      .open(ConfirmDialogComponent, { data: produto ? 'Remover produto' : 'Fechar pedido' })
      .afterClosed()
      .pipe(filter((ok) => ok === true))
      .subscribe(() =>
        produto ? this.estado.removerProduto(id, produto) : this.estado.fechar(id),
      );
  }

  adicionar(id: string, descricao: string, form: ProdutoFormComponent): void {
    this.estado.adicionarProduto(id, descricao, () => form.descricao.reset());
  }
}
