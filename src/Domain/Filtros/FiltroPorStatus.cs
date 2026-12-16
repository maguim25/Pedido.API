using Domain.Errors;
using Domain.Interfaces;
using Domain.Models;

namespace Domain.Filtros;

/// <summary>
/// Mantém somente os pedidos do status informado.
/// </summary>
public sealed class FiltroPorStatus : IFiltroPedidos
{
    private readonly StatusPedido _status;

    public FiltroPorStatus(StatusPedido status)
    {
        if (!Enum.IsDefined(status))
            throw new ErroDominio("Status do pedido inválido.");

        _status = status;
    }

    public IReadOnlyList<Pedido> Aplicar(IReadOnlyList<Pedido> pedidos)
    {
        ArgumentNullException.ThrowIfNull(pedidos);
        return pedidos.Where(pedido => pedido.Status == _status).ToArray();
    }
}
