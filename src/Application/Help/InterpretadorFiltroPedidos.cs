using Domain.Errors;
using Domain.Filtros;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Help;

/// <summary>
/// Converte o status informado na consulta no filtro correspondente.
/// </summary>
public static class InterpretadorFiltroPedidos
{
    public static IFiltroPedidos Interpretar(string? status)
    {
        if (string.IsNullOrWhiteSpace(status) || status.Equals("Todos", StringComparison.OrdinalIgnoreCase))
            return new FiltroTodos();

        if (!Enum.GetNames<StatusPedido>().Any(nome => nome.Equals(status, StringComparison.OrdinalIgnoreCase)))
            throw new ErroDominio("Status do pedido inválido. Utilize Aberto, Fechado ou Todos.");

        return new FiltroPorStatus(Enum.Parse<StatusPedido>(status, ignoreCase: true));
    }
}
