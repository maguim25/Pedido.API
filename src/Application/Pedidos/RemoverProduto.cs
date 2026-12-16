using Domain.Interfaces;
using Domain.Models;

namespace Application.Pedidos;

/// <summary>
/// Retira um produto de um pedido aberto.
/// </summary>
/// <param name="leitor">Busca o pedido antes de alterá-lo.</param>
/// <param name="escritor">Grava o pedido depois da remoção.</param>
public sealed class RemoverProduto(ILeitorPedidos leitor, IEscritorPedidos escritor)
{
    public async Task<Pedido> ExecutarAsync(string pedidoId, string produtoId, CancellationToken cancelamento = default)
    {
        var pedido = await leitor.BuscarPorIdAsync(pedidoId, cancelamento);
        pedido.RemoverProduto(produtoId);
        return await escritor.SalvarAsync(pedido, cancelamento);
    }
}
