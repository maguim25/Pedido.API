using Domain.Models;

namespace Domain.Interfaces;

/// <summary>
/// Contrato de gravação dos pedidos.
/// </summary>
public interface IEscritorPedidos
{
    Task<Pedido> SalvarAsync(Pedido pedido, CancellationToken cancelamento = default);
}
