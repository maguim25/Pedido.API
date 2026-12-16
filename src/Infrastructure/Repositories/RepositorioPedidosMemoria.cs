using Domain.Builders;
using Domain.Errors;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Database;

namespace Infrastructure.Repositories;

/// <summary>
/// Persiste pedidos em memória e simula latência na leitura e na gravação.
/// </summary>
public sealed class RepositorioPedidosMemoria : ILeitorPedidos, IEscritorPedidos
{
    private readonly BancoMemoriaO1<Pedido> _banco = new();
    private readonly TimeSpan _atraso;

    public RepositorioPedidosMemoria(TimeSpan atraso)
    {
        if (atraso < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(atraso));

        _atraso = atraso;
        CarregarDadosIniciais();
    }

    /// <summary>
    /// Grava pedidos de exemplo no dicionário para a listagem já retornar dados.
    /// </summary>
    private void CarregarDadosIniciais()
    {
        var cafe = new ProdutoBuilder()
            .ComId("11111111-1111-1111-1111-111111111111")
            .ComDescricao("Café especial")
            .Criar();
        var pao = new ProdutoBuilder()
            .ComId("22222222-2222-2222-2222-222222222222")
            .ComDescricao("Pão francês")
            .Criar();
        var leite = new ProdutoBuilder()
            .ComId("33333333-3333-3333-3333-333333333333")
            .ComDescricao("Leite integral")
            .Criar();

        var aberto = new PedidoBuilder()
            .ComId("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")
            .ComProduto(cafe)
            .ComProduto(pao)
            .Criar();
        var fechado = new PedidoBuilder()
            .ComId("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb")
            .ComStatus(StatusPedido.Fechado)
            .ComProduto(leite)
            .Criar();
        var vazio = new PedidoBuilder()
            .ComId("cccccccc-cccc-cccc-cccc-cccccccccccc")
            .Criar();

        _banco.Salvar(aberto.Id, aberto);
        _banco.Salvar(fechado.Id, fechado);
        _banco.Salvar(vazio.Id, vazio);
    }

    public async Task<IReadOnlyList<Pedido>> ListarAsync(CancellationToken cancelamento = default)
    {
        await Task.Delay(_atraso, cancelamento);
        return _banco.Listar();
    }

    public async Task<Pedido> BuscarPorIdAsync(string id, CancellationToken cancelamento = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ErroDominio("O identificador do pedido é obrigatório.");

        await Task.Delay(_atraso, cancelamento);

        return _banco.BuscarPorId(id) ?? throw new ErroDominio("Pedido não encontrado.");
    }

    public async Task<Pedido> SalvarAsync(Pedido pedido, CancellationToken cancelamento = default)
    {
        ArgumentNullException.ThrowIfNull(pedido);
        await Task.Delay(_atraso, cancelamento);
        _banco.Salvar(pedido.Id, pedido);
        return pedido;
    }
}
