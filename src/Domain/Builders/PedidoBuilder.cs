using Domain.Models;

namespace Domain.Builders;

/// <summary>
/// Constrói um pedido válido de forma fluente.
/// </summary>
public sealed class PedidoBuilder
{
    private string? _id = Guid.NewGuid().ToString("D");
    private StatusPedido _status = StatusPedido.Aberto;
    private readonly List<Produto> _produtos = [];

    public PedidoBuilder ComId(string? id)
    {
        _id = id;
        return this;
    }

    public PedidoBuilder ComStatus(StatusPedido status)
    {
        _status = status;
        return this;
    }

    public PedidoBuilder ComProduto(Produto produto)
    {
        ArgumentNullException.ThrowIfNull(produto);
        _produtos.Add(produto);
        return this;
    }

    public Pedido Criar() => Pedido.Reconstituir(_id, _status, _produtos);
}
