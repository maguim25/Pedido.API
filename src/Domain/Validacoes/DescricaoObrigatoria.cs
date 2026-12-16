using Domain.Errors;
using Domain.Interfaces;

namespace Domain.Validacoes;

/// <summary>
/// Exige que a descrição do produto não seja vazia.
/// </summary>
public sealed class DescricaoObrigatoria : IRegraDescricao
{
    public void Validar(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ErroDominio("A descrição do produto é obrigatória.");
    }
}
