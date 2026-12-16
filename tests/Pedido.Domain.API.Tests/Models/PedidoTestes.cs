using Domain.Builders;
using Domain.Errors;
using Domain.Models;

namespace Domain.Tests.Models;

public sealed class PedidoTestes
{
    [Fact]
    public void DeveIniciarPedidoAbertoSemProdutos()
    {
        var pedido = new PedidoBuilder().ComId("ped-1").Criar();

        Assert.Equal("ped-1", pedido.Id);
        Assert.Equal(StatusPedido.Aberto, pedido.Status);
        Assert.Empty(pedido.Produtos);
    }

    [Fact]
    public void DeveAdicionarProdutoEnquantoPedidoEstiverAberto()
    {
        var pedido = new PedidoBuilder().ComId("ped-1").Criar();
        var cafe = new ProdutoBuilder().ComId("cafe").ComDescricao("Café").Criar();
        var pao = new ProdutoBuilder().ComId("pao").ComDescricao("Pão").Criar();

        pedido.AdicionarProduto(cafe);
        pedido.AdicionarProduto(pao);

        Assert.Equal(["Café", "Pão"], pedido.Produtos.Select(produto => produto.Descricao).ToArray());
    }

    [Fact]
    public void DeveRemoverProdutoEnquantoPedidoEstiverAberto()
    {
        var cafe = new ProdutoBuilder().ComId("cafe").ComDescricao("Café").Criar();
        var pao = new ProdutoBuilder().ComId("pao").ComDescricao("Pão").Criar();
        var pedido = new PedidoBuilder().ComId("ped-1").ComProduto(cafe).ComProduto(pao).Criar();

        pedido.RemoverProduto(cafe.Id);

        Assert.Equal(["Pão"], pedido.Produtos.Select(produto => produto.Descricao).ToArray());
    }

    [Fact]
    public void DeveFecharPedidoQuandoHouverAoMenosUmProduto()
    {
        var pedido = new PedidoBuilder()
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .Criar();

        pedido.Fechar();

        Assert.Equal(StatusPedido.Fechado, pedido.Status);
    }

    [Fact]
    public void DeveImpedirFecharPedidoSemProduto()
    {
        var pedido = new PedidoBuilder().Criar();

        var erro = Assert.Throws<ErroDominio>(pedido.Fechar);

        Assert.Equal("O pedido só pode ser fechado se contiver ao menos um produto.", erro.Message);
        Assert.Equal(StatusPedido.Aberto, pedido.Status);
    }

    [Fact]
    public void DeveImpedirFecharPedidoJaFechado()
    {
        var pedido = PedidoFechado();

        var erro = Assert.Throws<ErroDominio>(pedido.Fechar);

        Assert.Equal("O pedido já está fechado.", erro.Message);
    }

    [Fact]
    public void DeveImpedirAdicionarProdutoQuandoPedidoEstiverFechado()
    {
        var pedido = PedidoFechado();

        var erro = Assert.Throws<ErroDominio>(() =>
            pedido.AdicionarProduto(new ProdutoBuilder().ComDescricao("Pão").Criar()));

        Assert.Equal("Não é possível adicionar produtos a um pedido fechado.", erro.Message);
        Assert.Single(pedido.Produtos);
    }

    [Fact]
    public void DeveImpedirRemoverProdutoQuandoPedidoEstiverFechado()
    {
        var produto = new ProdutoBuilder().ComId("cafe").ComDescricao("Café").Criar();
        var pedido = new PedidoBuilder().ComProduto(produto).ComStatus(StatusPedido.Fechado).Criar();

        var erro = Assert.Throws<ErroDominio>(() => pedido.RemoverProduto(produto.Id));

        Assert.Equal("Não é possível remover produtos de um pedido fechado.", erro.Message);
        Assert.Single(pedido.Produtos);
    }

    [Fact]
    public void DeveImpedirRemoverProdutoInexistente()
    {
        var pedido = new PedidoBuilder()
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .Criar();

        var erro = Assert.Throws<ErroDominio>(() => pedido.RemoverProduto("ausente"));

        Assert.Equal("Produto não encontrado no pedido.", erro.Message);
    }

    [Fact]
    public void DeveImpedirAdicionarOMesmoProdutoDuasVezes()
    {
        var produto = new ProdutoBuilder().ComId("cafe").ComDescricao("Café").Criar();
        var pedido = new PedidoBuilder().ComProduto(produto).Criar();

        var erro = Assert.Throws<ErroDominio>(() => pedido.AdicionarProduto(produto));

        Assert.Equal("O produto já está no pedido.", erro.Message);
    }

    [Fact]
    public void DeveExigirIdentificadorDoPedido()
    {
        var erro = Assert.Throws<ErroDominio>(() => new PedidoBuilder().ComId("  ").Criar());

        Assert.Equal("O identificador do pedido é obrigatório.", erro.Message);
    }

    private static Pedido PedidoFechado()
        => new PedidoBuilder()
            .ComProduto(new ProdutoBuilder().ComDescricao("Café").Criar())
            .ComStatus(StatusPedido.Fechado)
            .Criar();
}
