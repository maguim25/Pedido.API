using Domain.Errors;
using Domain.Validacoes;

namespace Domain.Models;

/// <summary>
/// Item do pedido, com descrição obrigatória de no máximo 50 caracteres.
/// </summary>
public sealed class Produto
{
    private Produto(string id, string descricao)
    {
        Id = id;
        Descricao = descricao;
    }

    public string Id { get; }

    public string Descricao { get; }

    public static Produto Criar(string? id, string? descricao, ValidadorDescricao? validador = null)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ErroDominio("O identificador do produto é obrigatório.");

        var texto = (validador ?? ValidadorDescricao.Padrao).Validar(descricao);
        return new Produto(id, texto);
    }
}
