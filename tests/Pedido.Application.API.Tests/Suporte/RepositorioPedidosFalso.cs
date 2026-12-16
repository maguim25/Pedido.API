using Domain.Interfaces;
using Domain.Errors;
using Domain.Models;

namespace Application.Tests.Suporte;

internal sealed class RepositorioPedidosFalso : ILeitorPedidos, IEscritorPedidos
{
    private readonly Dictionary<string, Pedido> _pedidos = new(StringComparer.Ordinal);
    private readonly List<Pedido> _salvos = [];

    public IReadOnlyList<Pedido> Salvos => _salvos;

    public void Semear(params Pedido[] pedidos)
    {
        foreach (var pedido in pedidos)
            _pedidos[pedido.Id] = pedido;
    }

    public Task<IReadOnlyList<Pedido>> ListarAsync(CancellationToken cancelamento = default)
        => Task.FromResult<IReadOnlyList<Pedido>>(_pedidos.Values.ToArray());

    public Task<Pedido> BuscarPorIdAsync(string id, CancellationToken cancelamento = default)
    {
        if (!_pedidos.TryGetValue(id, out var pedido))
            throw new ErroDominio("Pedido não encontrado.");

        return Task.FromResult(pedido);
    }

    public Task<Pedido> SalvarAsync(Pedido pedido, CancellationToken cancelamento = default)
    {
        _pedidos[pedido.Id] = pedido;
        _salvos.Add(pedido);
        return Task.FromResult(pedido);
    }
}
