using Domain.Builders;
using Domain.Errors;
using Domain.Models;

namespace Domain.Tests.Builders;

public sealed class PedidoBuilderTestes
{
    [Fact]
    public void DeveConstruirPedidoAberto()
    {
        var produto = new ProdutoBuilder().ComDescricao("Café").Criar();

        var pedido = new PedidoBuilder()
            .ComId("ped-1")
            .ComProduto(produto)
            .Criar();

        Assert.Equal("ped-1", pedido.Id);
        Assert.Equal(StatusPedido.Aberto, pedido.Status);
        Assert.Equal("Café", Assert.Single(pedido.Produtos).Descricao);
    }

    [Fact]
    public void DeveConstruirPedidoFechadoQuandoHouverProduto()
    {
        var pedido = new PedidoBuilder()
            .ComStatus(StatusPedido.Fechado)
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .Criar();

        Assert.Equal(StatusPedido.Fechado, pedido.Status);
    }

    [Fact]
    public void DeveRecusarPedidoFechadoSemProduto()
    {
        var erro = Assert.Throws<ErroDominio>(() =>
            new PedidoBuilder().ComStatus(StatusPedido.Fechado).Criar());

        Assert.Equal("O pedido só pode ser fechado se contiver ao menos um produto.", erro.Message);
    }

    [Fact]
    public void DeveGerarIdentificadorQuandoNaoInformado()
    {
        var pedido = new PedidoBuilder().Criar();

        Assert.False(string.IsNullOrWhiteSpace(pedido.Id));
        Assert.Equal(StatusPedido.Aberto, pedido.Status);
    }
}
