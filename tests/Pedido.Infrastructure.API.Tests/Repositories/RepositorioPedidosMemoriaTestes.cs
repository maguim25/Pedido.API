using System.Diagnostics;
using Domain.Builders;
using Domain.Errors;
using Domain.Models;
using Infrastructure.Repositories;

namespace Infrastructure.Tests.Repositories;

public sealed class RepositorioPedidosMemoriaTestes
{
    [Fact]
    public async Task DeveSalvarBuscarEListarPedido()
    {
        var repositorio = new RepositorioPedidosMemoria(TimeSpan.Zero);
        var pedido = new PedidoBuilder().ComId("ped-1").Criar();

        await repositorio.SalvarAsync(pedido);

        var obtido = await repositorio.BuscarPorIdAsync("ped-1");
        var listados = await repositorio.ListarAsync();

        Assert.Same(pedido, obtido);
        Assert.Contains(listados, item => item.Id == "ped-1");
    }

    [Fact]
    public async Task DeveCarregarPedidosDeExemploNoDicionario()
    {
        var repositorio = new RepositorioPedidosMemoria(TimeSpan.Zero);

        var aberto = await repositorio.BuscarPorIdAsync("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var fechado = await repositorio.BuscarPorIdAsync("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var vazio = await repositorio.BuscarPorIdAsync("cccccccc-cccc-cccc-cccc-cccccccccccc");

        Assert.Equal(StatusPedido.Aberto, aberto.Status);
        Assert.Equal(["Café especial", "Pão francês"], aberto.Produtos.Select(produto => produto.Descricao).ToArray());
        Assert.Equal(StatusPedido.Fechado, fechado.Status);
        Assert.Equal(["Leite integral"], fechado.Produtos.Select(produto => produto.Descricao).ToArray());
        Assert.Equal(StatusPedido.Aberto, vazio.Status);
        Assert.Empty(vazio.Produtos);
    }

    [Fact]
    public async Task DevePropagarErroDominioQuandoPedidoNaoExiste()
    {
        var repositorio = new RepositorioPedidosMemoria(TimeSpan.Zero);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => repositorio.BuscarPorIdAsync("ausente"));

        Assert.Equal("Pedido não encontrado.", erro.Message);
    }

    [Fact]
    public async Task DeveSimularLatenciaConfigurada()
    {
        var repositorio = new RepositorioPedidosMemoria(TimeSpan.FromMilliseconds(80));
        var relogio = Stopwatch.StartNew();

        await repositorio.ListarAsync();

        relogio.Stop();
        Assert.True(relogio.ElapsedMilliseconds >= 40, $"Latência observada: {relogio.ElapsedMilliseconds} ms.");
    }
}
