using Domain.Interfaces;

namespace Domain.Validacoes;

/// <summary>
/// Aplica, em sequência, as regras da descrição do produto.
/// </summary>
public sealed class ValidadorDescricao
{
    public static ValidadorDescricao Padrao { get; } = new(
    [
        new DescricaoObrigatoria(),
        new DescricaoTamanhoMaximo(50)
    ]);

    private readonly IReadOnlyList<IRegraDescricao> _regras;

    public ValidadorDescricao(IEnumerable<IRegraDescricao> regras)
    {
        ArgumentNullException.ThrowIfNull(regras);
        _regras = regras.ToArray();

        if (_regras.Count == 0)
            throw new ArgumentException("Ao menos uma regra de descrição é obrigatória.", nameof(regras));
    }

    public string Validar(string? descricao)
    {
        var texto = descricao?.Trim() ?? string.Empty;

        foreach (var regra in _regras)
            regra.Validar(texto);

        return texto;
    }
}
