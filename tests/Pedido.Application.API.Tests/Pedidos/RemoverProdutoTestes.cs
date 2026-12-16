using Application.Pedidos;
using Application.Tests.Suporte;
using Domain.Builders;
using Domain.Errors;
using Domain.Models;

namespace Application.Tests.Pedidos;

public sealed class RemoverProdutoTestes
{
    [Fact]
    public async Task DeveRemoverProdutoDoPedidoAberto()
    {
        var produto = new ProdutoBuilder().ComId("cafe").ComDescricao("Café").Criar();
        var pedido = new PedidoBuilder().ComId("ped-1").ComProduto(produto).Criar();
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(pedido);
        var caso = new RemoverProduto(repositorio, repositorio);

        var atualizado = await caso.ExecutarAsync("ped-1", produto.Id);

        Assert.Empty(atualizado.Produtos);
        Assert.Single(repositorio.Salvos);
    }

    [Fact]
    public async Task DeveRecusarPedidoFechadoSemSalvar()
    {
        var produto = new ProdutoBuilder().ComId("cafe").ComDescricao("Café").Criar();
        var pedido = new PedidoBuilder()
            .ComId("ped-1")
            .ComProduto(produto)
            .ComStatus(StatusPedido.Fechado)
            .Criar();
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(pedido);
        var caso = new RemoverProduto(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ped-1", produto.Id));

        Assert.Equal("Não é possível remover produtos de um pedido fechado.", erro.Message);
        Assert.Empty(repositorio.Salvos);
    }

    [Fact]
    public async Task DeveRecusarProdutoAusente()
    {
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(new PedidoBuilder().ComId("ped-1").Criar());
        var caso = new RemoverProduto(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ped-1", "ausente"));

        Assert.Equal("Produto não encontrado no pedido.", erro.Message);
        Assert.Empty(repositorio.Salvos);
    }
}
