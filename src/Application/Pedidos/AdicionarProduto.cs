using Domain.Builders;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Pedidos;

/// <summary>
/// Inclui um produto em um pedido aberto.
/// </summary>
/// <param name="leitor">Busca o pedido antes de alterá-lo.</param>
/// <param name="escritor">Grava o pedido depois da inclusão.</param>
public sealed class AdicionarProduto(ILeitorPedidos leitor, IEscritorPedidos escritor)
{
    public async Task<Pedido> ExecutarAsync(string pedidoId, string? descricao, CancellationToken cancelamento = default)
    {
        var produto = new ProdutoBuilder().ComDescricao(descricao).Criar();
        var pedido = await leitor.BuscarPorIdAsync(pedidoId, cancelamento);
        pedido.AdicionarProduto(produto);
        return await escritor.SalvarAsync(pedido, cancelamento);
    }
}
