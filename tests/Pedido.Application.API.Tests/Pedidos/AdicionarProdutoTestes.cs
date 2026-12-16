using Application.Pedidos;
using Application.Tests.Suporte;
using Domain.Builders;
using Domain.Errors;
using Domain.Models;

namespace Application.Tests.Pedidos;

public sealed class AdicionarProdutoTestes
{
    [Fact]
    public async Task DeveAdicionarProdutoAoPedidoAberto()
    {
        var repositorio = RepositorioCom(PedidoAberto());
        var caso = new AdicionarProduto(repositorio, repositorio);

        var pedido = await caso.ExecutarAsync("ped-1", "  Café  ");

        Assert.Equal("Café", Assert.Single(pedido.Produtos).Descricao);
        Assert.Single(repositorio.Salvos);
    }

    [Fact]
    public async Task DeveRecusarPedidoFechadoSemSalvar()
    {
        var repositorio = RepositorioCom(PedidoFechado());
        var caso = new AdicionarProduto(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ped-1", "Pão"));

        Assert.Equal("Não é possível adicionar produtos a um pedido fechado.", erro.Message);
        Assert.Empty(repositorio.Salvos);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task DeveRecusarDescricaoObrigatoriaSemSalvar(string? descricao)
    {
        var repositorio = RepositorioCom(PedidoAberto());
        var caso = new AdicionarProduto(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ped-1", descricao));

        Assert.Equal("A descrição do produto é obrigatória.", erro.Message);
        Assert.Empty(repositorio.Salvos);
    }

    [Fact]
    public async Task DeveRecusarDescricaoAcimaDe50CaracteresSemSalvar()
    {
        var repositorio = RepositorioCom(PedidoAberto());
        var caso = new AdicionarProduto(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() =>
            caso.ExecutarAsync("ped-1", new string('a', 51)));

        Assert.Equal("A descrição do produto deve ter no máximo 50 caracteres.", erro.Message);
        Assert.Empty(repositorio.Salvos);
    }

    [Fact]
    public async Task DevePropagarPedidoNaoEncontrado()
    {
        var repositorio = new RepositorioPedidosFalso();
        var caso = new AdicionarProduto(repositorio, repositorio);

        var erro = await Assert.ThrowsAsync<ErroDominio>(() => caso.ExecutarAsync("ausente", "Café"));

        Assert.Equal("Pedido não encontrado.", erro.Message);
    }

    private static RepositorioPedidosFalso RepositorioCom(Pedido pedido)
    {
        var repositorio = new RepositorioPedidosFalso();
        repositorio.Semear(pedido);
        return repositorio;
    }

    private static Pedido PedidoAberto() => new PedidoBuilder().ComId("ped-1").Criar();

    private static Pedido PedidoFechado()
        => new PedidoBuilder()
            .ComId("ped-1")
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .ComStatus(StatusPedido.Fechado)
            .Criar();
}
