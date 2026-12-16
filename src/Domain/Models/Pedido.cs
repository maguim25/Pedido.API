using Domain.Errors;

namespace Domain.Models;

/// <summary>
/// Agregado que representa um pedido da loja e protege as regras de inclusão, remoção e fechamento.
/// </summary>
public sealed class Pedido
{
    private readonly List<Produto> _produtos;

    private Pedido(string id, StatusPedido status, IEnumerable<Produto> produtos)
    {
        Id = id;
        Status = status;
        _produtos = [.. produtos];
    }

    public string Id { get; }

    public StatusPedido Status { get; private set; }

    public IReadOnlyList<Produto> Produtos => _produtos.ToArray();

    public static Pedido Reconstituir(string? id, StatusPedido status, IEnumerable<Produto> produtos)
    {
        ArgumentNullException.ThrowIfNull(produtos);

        if (string.IsNullOrWhiteSpace(id))
            throw new ErroDominio("O identificador do pedido é obrigatório.");

        if (!Enum.IsDefined(status))
            throw new ErroDominio("Status do pedido inválido.");

        var lista = produtos.ToArray();

        if (status == StatusPedido.Fechado && lista.Length == 0)
            throw new ErroDominio("O pedido só pode ser fechado se contiver ao menos um produto.");

        return new Pedido(id, status, lista);
    }

    public void AdicionarProduto(Produto produto)
    {
        ArgumentNullException.ThrowIfNull(produto);
        GarantirAberto("Não é possível adicionar produtos a um pedido fechado.");

        if (_produtos.Any(existente => existente.Id == produto.Id))
            throw new ErroDominio("O produto já está no pedido.");

        _produtos.Add(produto);
    }

    public void RemoverProduto(string? produtoId)
    {
        if (string.IsNullOrWhiteSpace(produtoId))
            throw new ErroDominio("O identificador do produto é obrigatório.");

        GarantirAberto("Não é possível remover produtos de um pedido fechado.");

        var indice = _produtos.FindIndex(produto => produto.Id == produtoId);
        if (indice < 0)
            throw new ErroDominio("Produto não encontrado no pedido.");

        _produtos.RemoveAt(indice);
    }

    public void Fechar()
    {
        if (Status == StatusPedido.Fechado)
            throw new ErroDominio("O pedido já está fechado.");

        if (_produtos.Count == 0)
            throw new ErroDominio("O pedido só pode ser fechado se contiver ao menos um produto.");

        Status = StatusPedido.Fechado;
    }

    private void GarantirAberto(string mensagem)
    {
        if (Status == StatusPedido.Fechado)
            throw new ErroDominio(mensagem);
    }
}
