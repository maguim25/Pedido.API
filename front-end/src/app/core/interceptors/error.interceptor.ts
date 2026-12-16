import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

function mensagem(e: HttpErrorResponse): string {
  if (e.status === 422 && typeof e.error?.mensagem === 'string') return e.error.mensagem;
  switch (e.status) {
    case 0:
    case 502:
    case 503:
    case 504:
      return 'Não foi possível conectar ao servidor.';
    case 404:
      return 'Recurso não encontrado.';
    case 409:
      return 'Conflito ao atualizar o pedido.';
    case 400:
    case 422:
      return 'Verifique os dados enviados.';
    default:
      return 'Não foi possível concluir a operação. Tente novamente.';
  }
}
export const errorInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(catchError((e: HttpErrorResponse) => throwError(() => new Error(mensagem(e)))));
