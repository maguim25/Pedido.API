using Application.Pedidos;
using Application.Tests.Suporte;
using Domain.Builders;
using Domain.Errors;
using Domain.Models;

namespace Application.Tests.Pedidos;

public sealed class FecharPedidoTestes
{
    [Fact]
    public async Task DeveFecharPedidoComProduto()
    {
        var pedido = new PedidoBuilder()
            .ComId("ped-1")
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .Criar();
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(pedido);
        var caso = new FecharPedido(repositorio, repositorio);

        var fechado = await caso.ExecutarAsync("ped-1");

        Assert.Equal(StatusPedido.Fechado, fechado.Status);
        Assert.Single(repositorio.Salvos);
    }

    [Fact]
    public async Task DeveRecusarPedidoSemProdutoEManterAberto()
    {
        var pedido = new PedidoBuilder().ComId("ped-1").Criar();
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(pedido);
        var caso = new FecharPedido(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ped-1"));

        Assert.Equal("O pedido só pode ser fechado se contiver ao menos um produto.", erro.Message);
        Assert.Equal(StatusPedido.Aberto, pedido.Status);
        Assert.Empty(repositorio.Salvos);
    }

    [Fact]
    public async Task DeveRecusarPedidoJaFechado()
    {
        var pedido = new PedidoBuilder()
            .ComId("ped-1")
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .ComStatus(StatusPedido.Fechado)
            .Criar();
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(pedido);
        var caso = new FecharPedido(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ped-1"));

        Assert.Equal("O pedido já está fechado.", erro.Message);
        Assert.Empty(repositorio.Salvos);
    }

    [Fact]
    public async Task DevePropagarPedidoNaoEncontrado()
    {
        var repositorio = new RepositorioPedidosFalso();
        var caso = new FecharPedido(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ausente"));

        Assert.Equal("Pedido não encontrado.", erro.Message);
    }
}
