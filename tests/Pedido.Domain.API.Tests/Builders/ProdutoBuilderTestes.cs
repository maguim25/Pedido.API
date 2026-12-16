using Domain.Builders;
using Domain.Errors;

namespace Domain.Tests.Builders;

public sealed class ProdutoBuilderTestes
{
    [Fact]
    public void DeveConstruirProdutoValidoDeFormaFluente()
    {
        var produto = new ProdutoBuilder()
            .ComId("prod-1")
            .ComDescricao("  Pão francês  ")
            .Criar();

        Assert.Equal("prod-1", produto.Id);
        Assert.Equal("Pão francês", produto.Descricao);
    }

    [Fact]
    public void DeveGerarIdentificadorQuandoNaoInformado()
    {
        var produto = new ProdutoBuilder().ComDescricao("Café").Criar();

        Assert.False(string.IsNullOrWhiteSpace(produto.Id));
    }

    [Fact]
    public void DeveRecusarDescricaoAcimaDoLimite()
    {
        var erro = Assert.Throws<ErroDominio>(() =>
            new ProdutoBuilder().ComDescricao(new string('b', 51)).Criar());

        Assert.Equal("A descrição do produto deve ter no máximo 50 caracteres.", erro.Message);
    }

    [Fact]
    public void DeveRecusarDescricaoVazia()
    {
        var erro = Assert.Throws<ErroDominio>(() => new ProdutoBuilder().Criar());

        Assert.Equal("A descrição do produto é obrigatória.", erro.Message);
    }
}
