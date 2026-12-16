using Domain.Builders;
using Domain.Errors;
using Domain.Filtros;
using Domain.Models;

namespace Domain.Tests.Filtros;

public sealed class FiltroPedidosTestes
{
    [Fact]
    public void FiltroTodosDeveManterOsPedidos()
    {
        var pedidos = new[] { PedidoAberto(), PedidoFechado() };

        var resultado = new FiltroTodos().Aplicar(pedidos);

        Assert.Equal(2, resultado.Count);
    }

    [Fact]
    public void FiltroPorStatusDeveManterSomenteOStatusInformado()
    {
        var resultado = new FiltroPorStatus(StatusPedido.Aberto).Aplicar([PedidoAberto(), PedidoFechado()]);

        var pedido = Assert.Single(resultado);
        Assert.Equal(StatusPedido.Aberto, pedido.Status);
    }

    [Fact]
    public void FiltroPorStatusDeveRecusarStatusIndefinido()
    {
        var erro = Assert.Throws<ErroDominio>(() => new FiltroPorStatus((StatusPedido)0));

        Assert.Equal("Status do pedido inválido.", erro.Message);
    }

    private static Pedido PedidoAberto() => new PedidoBuilder().ComId("aberto").Criar();

    private static Pedido PedidoFechado()
        => new PedidoBuilder()
            .ComId("fechado")
            .ComStatus(StatusPedido.Fechado)
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .Criar();
}
