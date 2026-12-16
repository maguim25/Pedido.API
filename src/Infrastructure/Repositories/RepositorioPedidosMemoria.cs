using Domain.Interfaces;
using Domain.Errors;
using Domain.Models;
using Infrastructure.Database;

namespace Infrastructure.Repositories;

/// <summary>
/// Persiste pedidos em memória e simula latência na leitura e na gravação.
/// </summary>
public sealed class RepositorioPedidosMemoria : ILeitorPedidos, IEscritorPedidos
{
    private readonly BancoMemoriaO1<Pedido> _banco = new();
    private readonly TimeSpan _atraso;

    public RepositorioPedidosMemoria(TimeSpan atraso)
    {
        if (atraso < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(atraso));

        _atraso = atraso;
    }

    public async Task<IReadOnlyList<Pedido>> ListarAsync(CancellationToken cancelamento = default)
    {
        await Task.Delay(_atraso, cancelamento);
        return _banco.Listar();
    }

    public async Task<Pedido> BuscarPorIdAsync(string id, CancellationToken cancelamento = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ErroDominio("O identificador do pedido é obrigatório.");

        await Task.Delay(_atraso, cancelamento);

        return _banco.BuscarPorId(id) ?? throw new ErroDominio("Pedido não encontrado.");
    }

    public async Task<Pedido> SalvarAsync(Pedido pedido, CancellationToken cancelamento = default)
    {
        ArgumentNullException.ThrowIfNull(pedido);
        await Task.Delay(_atraso, cancelamento);
        _banco.Salvar(pedido.Id, pedido);
        return pedido;
    }
}
