namespace Domain.Interfaces;

/// <summary>
/// Contrato de uma regra aplicável à descrição do produto.
/// </summary>
public interface IRegraDescricao
{
    void Validar(string descricao);
}
