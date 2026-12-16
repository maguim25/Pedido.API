using Domain.Models;

namespace Domain.Interfaces;

/// <summary>
/// Contrato para filtrar pedidos sem alterar o caso de uso de listagem.
/// </summary>
public interface IFiltroPedidos
{
    IReadOnlyList<Pedido> Aplicar(IReadOnlyList<Pedido> pedidos);
}
