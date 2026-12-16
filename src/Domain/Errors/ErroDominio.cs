namespace Domain.Errors;

/// <summary>
/// Falha causada pela violação de uma regra do negócio.
/// </summary>
public sealed class ErroDominio : Exception
{
    public ErroDominio(string mensagem) : base(mensagem)
    {
        if (string.IsNullOrWhiteSpace(mensagem))
            throw new ArgumentException("A mensagem do erro de domínio é obrigatória.", nameof(mensagem));
    }
}
