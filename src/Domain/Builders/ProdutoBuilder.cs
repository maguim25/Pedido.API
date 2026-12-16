using Domain.Models;
using Domain.Validacoes;

namespace Domain.Builders;

/// <summary>
/// Constrói um produto válido de forma fluente.
/// </summary>
public sealed class ProdutoBuilder
{
    private string? _id = Guid.NewGuid().ToString("D");
    private string? _descricao;
    private ValidadorDescricao? _validador;

    public ProdutoBuilder ComId(string? id)
    {
        _id = id;
        return this;
    }

    public ProdutoBuilder ComDescricao(string? descricao)
    {
        _descricao = descricao;
        return this;
    }

    public ProdutoBuilder ComValidador(ValidadorDescricao validador)
    {
        ArgumentNullException.ThrowIfNull(validador);
        _validador = validador;
        return this;
    }

    public Produto Criar() => Produto.Criar(_id, _descricao, _validador);
}
