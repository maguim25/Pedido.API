using Domain.Builders;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Pedidos;

/// <summary>
/// Cria um pedido aberto e o persiste.
/// </summary>
/// <param name="escritor">Só precisa gravar; o pedido novo ainda não existe para ser lido.</param>
public sealed class IniciarPedido(IEscritorPedidos escritor)
{
    public async Task<Pedido> ExecutarAsync(CancellationToken cancelamento = default)
    {
        var pedido = new PedidoBuilder().Criar();
        return await escritor.SalvarAsync(pedido, cancelamento);
    }
}
