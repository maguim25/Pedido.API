using Application.Pedidos;
using Domain.Interfaces;
using Infrastructure.Repositories;

namespace Presentation.Pedidos;

/// <summary>
/// Registra os casos de uso e o repositório de pedidos no contêiner de dependências.
/// </summary>
public static class PedidosInjecao
{
    public static IServiceCollection AdicionarPedidos(this IServiceCollection servicos, TimeSpan atraso)
    {
        ArgumentNullException.ThrowIfNull(servicos);

        // Singleton: o banco em memória precisa ser o mesmo durante toda a execução da API.
        // Se cada requisição criasse um repositório, os pedidos gravados se perderiam.
        servicos.AddSingleton(new RepositorioPedidosMemoria(atraso));

        // A leitura e a escrita apontam para essa mesma instância.
        // Quem só lista depende de ILeitorPedidos; quem só grava, de IEscritorPedidos.
        servicos.AddSingleton<ILeitorPedidos>(provedor => provedor.GetRequiredService<RepositorioPedidosMemoria>());
        servicos.AddSingleton<IEscritorPedidos>(provedor => provedor.GetRequiredService<RepositorioPedidosMemoria>());

        // Scoped: um caso de uso por requisição. Eles não guardam estado;
        // o repositório compartilhado é que mantém os pedidos.
        servicos.AddScoped<ListarPedidos>();
        servicos.AddScoped<IniciarPedido>();
        servicos.AddScoped<AdicionarProduto>();
        servicos.AddScoped<RemoverProduto>();
        servicos.AddScoped<FecharPedido>();
        return servicos;
    }
}
