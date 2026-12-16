namespace Domain;

/// <summary>
/// Dados enviados para incluir um produto no pedido.
/// </summary>
public sealed record AdicionarProdutoRequest(string? Descricao);
