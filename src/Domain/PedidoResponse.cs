using Domain.Models;

namespace Domain;

/// <summary>
/// Representação de um produto retornada pela API.
/// </summary>
public sealed record ProdutoResponse(string Id, string Descricao);

/// <summary>
/// Representação de um pedido retornada pela API.
/// </summary>
public sealed record PedidoResponse(string Id, string Status, IReadOnlyList<ProdutoResponse> Produtos)
{
    public static PedidoResponse Criar(Pedido pedido)
    {
        ArgumentNullException.ThrowIfNull(pedido);

        return new PedidoResponse(
            pedido.Id,
            pedido.Status.ToString(),
            pedido.Produtos.Select(produto => new ProdutoResponse(produto.Id, produto.Descricao)).ToArray());
    }
}
