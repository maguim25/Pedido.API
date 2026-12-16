using Domain.Interfaces;
using Domain.Models;

namespace Application.Pedidos;

/// <summary>
/// Fecha um pedido que contenha ao menos um produto.
/// </summary>
/// <param name="leitor">Busca o pedido antes de fechá-lo.</param>
/// <param name="escritor">Grava o pedido depois da mudança de status.</param>
public sealed class FecharPedido(ILeitorPedidos leitor, IEscritorPedidos escritor)
{
    public async Task<Pedido> ExecutarAsync(string pedidoId, CancellationToken cancelamento = default)
    {
        var pedido = await leitor.BuscarPorIdAsync(pedidoId, cancelamento);
        pedido.Fechar();
        return await escritor.SalvarAsync(pedido, cancelamento);
    }
}
