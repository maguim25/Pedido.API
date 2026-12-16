using Domain.Interfaces;
using Domain.Models;

namespace Domain.Filtros;

/// <summary>
/// Mantém todos os pedidos, sem restringir o status.
/// </summary>
public sealed class FiltroTodos : IFiltroPedidos
{
    public IReadOnlyList<Pedido> Aplicar(IReadOnlyList<Pedido> pedidos)
    {
        ArgumentNullException.ThrowIfNull(pedidos);
        return pedidos.ToArray();
    }
}
