import { Injectable, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  BehaviorSubject,
  EMPTY,
  Observable,
  Subject,
  catchError,
  exhaustMap,
  finalize,
  forkJoin,
  map,
  switchMap,
} from 'rxjs';
import { NotificationService } from '../../../core/services/notification.service';
import { Filtro, PedidoStatus } from '../enums/pedido-status.enum';
import { Pedido } from '../models/pedido.model';
import { PedidoService } from '../services/pedido.service';

interface Operacao {
  requisicao: Observable<Pedido>;
  mensagem: string;
  sucesso?: (pedido: Pedido) => void;
}
@Injectable()
export class PedidoFacade {
  private api = inject(PedidoService);
  private avisos = inject(NotificationService);
  private pedidos = new BehaviorSubject<Pedido[]>([]);
  private selecionado = new BehaviorSubject<Pedido | null>(null);
  private filtro = new BehaviorSubject<Filtro>('Todos');
  private loading = new BehaviorSubject(false);
  private processing = new BehaviorSubject(false);
  private error = new BehaviorSubject<string | null>(null);
  private completos = new BehaviorSubject<Pedido[] | null>(null);
  private erroConsulta = new BehaviorSubject<string | null>(null);
  readonly erroConsulta$ = this.erroConsulta.asObservable();
  private consultas = new Subject<string | null>();
  private operacoes = new Subject<Operacao>();
  private id: string | null = null;
  readonly pedidos$ = this.pedidos.asObservable();
  readonly pedidoSelecionado$ = this.selecionado.asObservable();
  readonly statusFiltro$ = this.filtro.asObservable();
  readonly loading$ = this.loading.asObservable();
  readonly processing$ = this.processing.asObservable();
  readonly error$ = this.error.asObservable();
  readonly indicadores$ = this.completos.pipe(
    map((lista) => [
      { nome: 'Total de pedidos', icone: 'receipt_long', valor: lista?.length },
      {
        nome: 'Pedidos abertos',
        icone: 'schedule',
        valor: lista?.filter((p) => p.status === PedidoStatus.Aberto).length,
      },
      {
        nome: 'Pedidos fechados',
        icone: 'task_alt',
        valor: lista?.filter((p) => p.status === PedidoStatus.Fechado).length,
      },
    ]),
  );
  constructor() {
    this.consultas
      .pipe(
        switchMap((id) => {
          this.erroConsulta.next(null);
          this.loading.next(true);
          this.error.next(null);
          this.selecionado.next(null);
          this.pedidos.next([]);
          const filtro = this.filtro.value;
          const consulta =
            id !== null || filtro === 'Todos'
              ? this.api
                  .listar(id === null ? 'Todos' : undefined)
                  .pipe(map((todos) => ({ todos, linhas: todos })))
              : forkJoin({ todos: this.api.listar(), linhas: this.api.listar(filtro) });
          return consulta.pipe(
            catchError((e: Error) => {
              this.erroConsulta.next(e.message);
              this.error.next(e.message);
              return EMPTY;
            }),
            finalize(() => this.loading.next(false)),
          );
        }),
        takeUntilDestroyed(),
      )
      .subscribe(({ todos, linhas }) => {
        this.completos.next(todos);
        this.pedidos.next(linhas);
        this.selecionado.next(todos.find((p) => p.id === this.id) ?? null);
      });
    this.operacoes
      .pipe(
        exhaustMap((op) => {
          this.processing.next(true);
          this.error.next(null);
          return op.requisicao.pipe(
            map((pedido) => ({ pedido, op })),
            catchError((e: Error) => {
              this.error.next(e.message);
              this.avisos.exibir(e.message);
              return EMPTY;
            }),
            finalize(() => this.processing.next(false)),
          );
        }),
        takeUntilDestroyed(),
      )
      .subscribe(({ pedido, op }) => {
        const atualizar = (lista: Pedido[]) =>
          lista.some((p) => p.id === pedido.id)
            ? lista.map((p) => (p.id === pedido.id ? pedido : p))
            : [...lista, pedido];
        this.completos.next(atualizar(this.completos.value ?? []));
        if (this.id === pedido.id) {
          this.selecionado.next(pedido);
          this.pedidos.next(atualizar(this.pedidos.value));
        } else if (this.id === null) {
          if (!op.sucesso || !pedido.id) this.listar();
          else if (this.filtro.value === 'Todos') this.pedidos.next(atualizar(this.pedidos.value));
        }
        this.avisos.exibir(op.mensagem);
        op.sucesso?.(pedido);
      });
  }

  listar(): void {
    this.id = null;
    this.consultas.next(null);
  }

  selecionar(id: string): void {
    this.id = id;
    this.consultas.next(id);
  }

  filtrar(status: Filtro): void {
    if (status !== this.filtro.value) {
      this.filtro.next(status);
      this.listar();
    }
  }

  iniciar(sucesso: (p: Pedido) => void): void {
    this.operacoes.next({ requisicao: this.api.iniciar(), mensagem: 'Pedido criado.', sucesso });
  }

  adicionarProduto(id: string, descricao: string, sucesso: () => void): void {
    this.operacoes.next({
      requisicao: this.api.adicionarProduto(id, { descricao }),
      mensagem: 'Produto adicionado.',
      sucesso,
    });
  }

  removerProduto(id: string, produtoId: string): void {
    this.operacoes.next({
      requisicao: this.api.removerProduto(id, produtoId),
      mensagem: 'Produto removido.',
    });
  }

  fechar(id: string): void {
    this.operacoes.next({ requisicao: this.api.fechar(id), mensagem: 'Pedido fechado.' });
  }
}
