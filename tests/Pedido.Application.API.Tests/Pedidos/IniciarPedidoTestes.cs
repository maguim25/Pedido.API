using Application.Pedidos;
using Application.Tests.Suporte;
using Domain.Models;

namespace Application.Tests.Pedidos;

public sealed class IniciarPedidoTestes
{
    [Fact]
    public async Task DeveCriarPedidoAbertoESalvar()
    {
        var repositorio = new RepositorioPedidosFalso();
        var caso = new IniciarPedido(repositorio);

        var pedido = await caso.ExecutarAsync();

        Assert.Equal(StatusPedido.Aberto, pedido.Status);
        Assert.Empty(pedido.Produtos);
        Assert.Same(pedido, Assert.Single(repositorio.Salvos));
    }
}
