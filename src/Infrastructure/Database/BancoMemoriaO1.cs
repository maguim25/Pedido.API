namespace Infrastructure.Database;

/// <summary>
/// Armazena entidades em memória com busca, gravação e remoção por identificador em tempo constante.
/// </summary>
public sealed class BancoMemoriaO1<T> where T : class
{
    // Dictionary garante busca, gravação e remoção por identificador em tempo constante O(1).
    private readonly Dictionary<string, T> _registros = new(StringComparer.Ordinal);
    private readonly Lock _trava = new();

    public T? BuscarPorId(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        lock (_trava)
            return _registros.TryGetValue(id, out var entidade) ? entidade : null;
    }

    public void Salvar(string id, T entidade)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(entidade);

        lock (_trava)
            _registros[id] = entidade;
    }

    public bool Remover(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        lock (_trava)
            return _registros.Remove(id);
    }

    public IReadOnlyList<T> Listar()
    {
        lock (_trava)
            return _registros.Values.ToArray();
    }
}
