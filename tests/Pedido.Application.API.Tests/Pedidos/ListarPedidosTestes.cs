using Application.Pedidos;
using Application.Tests.Suporte;
using Domain.Builders;
using Domain.Filtros;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Tests.Pedidos;

public sealed class ListarPedidosTestes
{
    [Fact]
    public async Task DeveListarTodosOsPedidos()
    {
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(PedidoAberto("a"), PedidoFechado("f"));
        var caso = new ListarPedidos(repositorio);

        var pedidos = await caso.ExecutarAsync();

        Assert.Equal(2, pedidos.Count);
    }

    [Fact]
    public async Task DeveAplicarFiltroPorStatus()
    {
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(PedidoAberto("a"), PedidoFechado("f"));
        var caso = new ListarPedidos(repositorio);

        var pedidos = await caso.ExecutarAsync(new FiltroPorStatus(StatusPedido.Fechado));

        var pedido = Assert.Single(pedidos);
        Assert.Equal("f", pedido.Id);
    }

    [Fact]
    public async Task DeveAceitarFiltroNovoSemAlterarOCasoDeUso()
    {
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(PedidoAberto("vazio"), PedidoFechado("com-produto"));
        var caso = new ListarPedidos(repositorio);

        var pedidos = await caso.ExecutarAsync(new FiltroComProdutos());

        var pedido = Assert.Single(pedidos);
        Assert.Equal("com-produto", pedido.Id);
    }

    private static Pedido PedidoAberto(string id) => new PedidoBuilder().ComId(id).Criar();

    private static Pedido PedidoFechado(string id)
        => new PedidoBuilder()
            .ComId(id)
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .ComStatus(StatusPedido.Fechado)
            .Criar();

    private sealed class FiltroComProdutos : IFiltroPedidos
    {
        public IReadOnlyList<Pedido> Aplicar(IReadOnlyList<Pedido> pedidos)
            => pedidos.Where(pedido => pedido.Produtos.Count > 0).ToArray();
    }
}
