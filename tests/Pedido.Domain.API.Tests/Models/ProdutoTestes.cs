using Domain.Errors;
using Domain.Models;
using Domain.Interfaces;
using Domain.Validacoes;

namespace Domain.Tests.Models;

public sealed class ProdutoTestes
{
    [Fact]
    public void DeveCriarProdutoComDescricaoValida()
    {
        var produto = Produto.Criar("prod-1", "  Café especial  ");

        Assert.Equal("prod-1", produto.Id);
        Assert.Equal("Café especial", produto.Descricao);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveExigirDescricaoObrigatoria(string? descricao)
    {
        var erro = Assert.Throws<ErroDominio>(() => Produto.Criar("prod-1", descricao));

        Assert.Equal("A descrição do produto é obrigatória.", erro.Message);
    }

    [Fact]
    public void DeveAceitarDescricaoCom50Caracteres()
    {
        var descricao = new string('a', 50);

        var produto = Produto.Criar("prod-1", descricao);

        Assert.Equal(50, produto.Descricao.Length);
    }

    [Fact]
    public void DeveRecusarDescricaoComMaisDe50Caracteres()
    {
        var erro = Assert.Throws<ErroDominio>(() => Produto.Criar("prod-1", new string('a', 51)));

        Assert.Equal("A descrição do produto deve ter no máximo 50 caracteres.", erro.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveExigirIdentificador(string? id)
    {
        var erro = Assert.Throws<ErroDominio>(() => Produto.Criar(id, "Café"));

        Assert.Equal("O identificador do produto é obrigatório.", erro.Message);
    }

    [Fact]
    public void DeveAceitarNovaRegraDeDescricaoSemAlterarAsRegrasExistentes()
    {
        var validador = new ValidadorDescricao(
        [
            new DescricaoObrigatoria(),
            new DescricaoTamanhoMaximo(50),
            new DescricaoSemPalavraProibida()
        ]);

        var erro = Assert.Throws<ErroDominio>(() => Produto.Criar("prod-1", "item proibido", validador));

        Assert.Equal("Descrição não permitida.", erro.Message);
    }

    private sealed class DescricaoSemPalavraProibida : IRegraDescricao
    {
        public void Validar(string descricao)
        {
            if (descricao.Contains("proibido", StringComparison.OrdinalIgnoreCase))
                throw new ErroDominio("Descrição não permitida.");
        }
    }
}
