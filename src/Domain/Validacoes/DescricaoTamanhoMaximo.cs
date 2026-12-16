using Domain.Errors;
using Domain.Interfaces;

namespace Domain.Validacoes;

/// <summary>
/// Limita a quantidade de caracteres da descrição do produto.
/// </summary>
public sealed class DescricaoTamanhoMaximo : IRegraDescricao
{
    private readonly int _maximo;

    public DescricaoTamanhoMaximo(int maximo)
    {
        if (maximo <= 0)
            throw new ArgumentOutOfRangeException(nameof(maximo), "O tamanho máximo da descrição deve ser positivo.");

        _maximo = maximo;
    }

    public void Validar(string descricao)
    {
        if (descricao.Length > _maximo)
            throw new ErroDominio($"A descrição do produto deve ter no máximo {_maximo} caracteres.");
    }
}
