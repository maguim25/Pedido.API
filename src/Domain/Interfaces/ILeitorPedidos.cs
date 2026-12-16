using Domain.Models;

namespace Domain.Interfaces;

/// <summary>
/// Contrato de leitura dos pedidos.
/// </summary>
public interface ILeitorPedidos
{
    Task<IReadOnlyList<Pedido>> ListarAsync(CancellationToken cancelamento = default);

    Task<Pedido> BuscarPorIdAsync(string id, CancellationToken cancelamento = default);
}
