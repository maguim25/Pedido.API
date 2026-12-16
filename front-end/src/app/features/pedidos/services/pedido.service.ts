import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { AdicionarProdutoDto } from '../dtos/adicionar-produto.dto';
import { Filtro } from '../enums/pedido-status.enum';
import { Pedido } from '../models/pedido.model';

@Injectable({ providedIn: 'root' })
export class PedidoService {
  private http = inject(HttpClient);
  private url = environment.apiUrl + '/pedidos';
  listar(status?: Filtro): Observable<Pedido[]> {
    const params = status ? new HttpParams().set('status', status) : new HttpParams();
    return this.http.get<Pedido[]>(this.url, { params });
  }

  iniciar(): Observable<Pedido> {
    return this.http.post<Pedido>(this.url, null);
  }

  adicionarProduto(id: string, produto: AdicionarProdutoDto): Observable<Pedido> {
    return this.http.post<Pedido>(this.produtos(id), produto);
  }

  removerProduto(id: string, produtoId: string): Observable<Pedido> {
    return this.http.delete<Pedido>(this.produtos(id) + '/' + encodeURIComponent(produtoId));
  }

  fechar(id: string): Observable<Pedido> {
    return this.http.post<Pedido>(this.url + '/' + encodeURIComponent(id) + '/fechar', null);
  }

  private produtos(id: string): string {
    return this.url + '/' + encodeURIComponent(id) + '/produtos';
  }
}
