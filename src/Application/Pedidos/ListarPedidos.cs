using Domain.Interfaces;
using Domain.Filtros;
using Domain.Models;

namespace Application.Pedidos;

/// <summary>
/// Lista os pedidos registrados, aplicando um filtro.
/// </summary>
/// <param name="leitor">Só precisa ler; listar não grava pedido.</param>
public sealed class ListarPedidos(ILeitorPedidos leitor)
{
    public Task<IReadOnlyList<Pedido>> ExecutarAsync(CancellationToken cancelamento = default)
        => ExecutarAsync(new FiltroTodos(), cancelamento);

    public async Task<IReadOnlyList<Pedido>> ExecutarAsync(IFiltroPedidos filtro, CancellationToken cancelamento = default)
    {
        ArgumentNullException.ThrowIfNull(filtro);
        var pedidos = await leitor.ListarAsync(cancelamento);
        return filtro.Aplicar(pedidos);
    }
}
