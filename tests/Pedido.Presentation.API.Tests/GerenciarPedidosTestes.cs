using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Presentation.Tests;

public sealed class GerenciarPedidosTestes : IClassFixture<FabricaApi>, IDisposable
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _cliente;

    public GerenciarPedidosTestes(FabricaApi fabrica) => _cliente = fabrica.CreateClient();

    public void Dispose() => _cliente.Dispose();

    [Fact]
    public async Task DeveIniciarPedidoAberto()
    {
        var pedido = await IniciarAsync();

        Assert.Equal("Aberto", pedido.Status);
        Assert.Empty(pedido.Produtos);
    }

    [Fact]
    public async Task DeveAdicionarERemoverProdutoEnquantoPedidoEstiverAberto()
    {
        var pedido = await IniciarAsync();
        var comCafe = await AdicionarAsync(pedido.Id, "Café");
        var comPao = await AdicionarAsync(pedido.Id, "Pão");
        var produtoRemovido = comCafe.Produtos[0].Id;

        var resposta = await _cliente.DeleteAsync($"/pedidos/{pedido.Id}/produtos/{produtoRemovido}");
        var atualizado = await LerPedidoAsync(resposta);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(["Pão"], atualizado.Produtos.Select(produto => produto.Descricao).ToArray());
        Assert.Equal(["Café", "Pão"], comPao.Produtos.Select(produto => produto.Descricao).ToArray());
    }

    [Fact]
    public async Task DeveImpedirFecharPedidoSemProduto()
    {
        var pedido = await IniciarAsync();

        var resposta = await _cliente.PostAsync($"/pedidos/{pedido.Id}/fechar", null);
        var erro = await LerErroAsync(resposta);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        Assert.Equal("O pedido só pode ser fechado se contiver ao menos um produto.", erro.Mensagem);
    }

    [Fact]
    public async Task DeveFecharPedidoComProdutoEImpedirAlterarProdutos()
    {
        var pedido = await IniciarAsync();
        var comProduto = await AdicionarAsync(pedido.Id, "Café");

        var fechamento = await _cliente.PostAsync($"/pedidos/{pedido.Id}/fechar", null);
        var fechado = await LerPedidoAsync(fechamento);
        var adicao = await _cliente.PostAsJsonAsync($"/pedidos/{pedido.Id}/produtos", new { descricao = "Pão" });
        var erroAdicao = await LerErroAsync(adicao);
        var remocao = await _cliente.DeleteAsync($"/pedidos/{pedido.Id}/produtos/{comProduto.Produtos[0].Id}");
        var erroRemocao = await LerErroAsync(remocao);

        Assert.Equal(HttpStatusCode.OK, fechamento.StatusCode);
        Assert.Equal("Fechado", fechado.Status);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, adicao.StatusCode);
        Assert.Equal("Não é possível adicionar produtos a um pedido fechado.", erroAdicao.Mensagem);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, remocao.StatusCode);
        Assert.Equal("Não é possível remover produtos de um pedido fechado.", erroRemocao.Mensagem);
    }

    [Fact]
    public async Task DeveListarPedidosFiltrandoPorStatus()
    {
        var aberto = await IniciarAsync();
        var fechado = await IniciarAsync();
        await AdicionarAsync(fechado.Id, "Café");
        var fechamento = await _cliente.PostAsync($"/pedidos/{fechado.Id}/fechar", null);
        Assert.Equal(HttpStatusCode.OK, fechamento.StatusCode);

        var todos = await ListarAsync(null);
        var abertos = await ListarAsync("Aberto");
        var fechados = await ListarAsync("fechado");
        var todosPorNome = await ListarAsync("Todos");

        Assert.Contains(todos, pedido => pedido.Id == aberto.Id);
        Assert.Contains(todos, pedido => pedido.Id == fechado.Id);
        Assert.Contains(abertos, pedido => pedido.Id == aberto.Id);
        Assert.DoesNotContain(abertos, pedido => pedido.Id == fechado.Id);
        Assert.Contains(fechados, pedido => pedido.Id == fechado.Id);
        Assert.DoesNotContain(fechados, pedido => pedido.Id == aberto.Id);
        Assert.Contains(todosPorNome, pedido => pedido.Id == aberto.Id);
        Assert.Contains(todosPorNome, pedido => pedido.Id == fechado.Id);
    }

    [Fact]
    public async Task DeveRecusarDescricaoInvalida()
    {
        var pedido = await IniciarAsync();

        var vazia = await _cliente.PostAsJsonAsync($"/pedidos/{pedido.Id}/produtos", new { descricao = "   " });
        var longa = await _cliente.PostAsJsonAsync(
            $"/pedidos/{pedido.Id}/produtos",
            new { descricao = new string('a', 51) });
        var limite = await AdicionarAsync(pedido.Id, new string('b', 50));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, vazia.StatusCode);
        Assert.Equal("A descrição do produto é obrigatória.", (await LerErroAsync(vazia)).Mensagem);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longa.StatusCode);
        Assert.Equal("A descrição do produto deve ter no máximo 50 caracteres.", (await LerErroAsync(longa)).Mensagem);
        Assert.Equal(50, Assert.Single(limite.Produtos).Descricao.Length);
    }

    [Fact]
    public async Task DeveRecusarStatusDeFiltroInvalido()
    {
        var resposta = await _cliente.GetAsync("/pedidos?status=1");
        var erro = await LerErroAsync(resposta);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        Assert.Contains("inválido", erro.Mensagem, StringComparison.OrdinalIgnoreCase);
    }

    private async Task<PedidoDto> IniciarAsync()
    {
        var resposta = await _cliente.PostAsync("/pedidos", null);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        return await LerPedidoAsync(resposta);
    }

    private async Task<PedidoDto> AdicionarAsync(string pedidoId, string descricao)
    {
        var resposta = await _cliente.PostAsJsonAsync($"/pedidos/{pedidoId}/produtos", new { descricao });
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await LerPedidoAsync(resposta);
    }

    private async Task<IReadOnlyList<PedidoDto>> ListarAsync(string? status)
    {
        var rota = string.IsNullOrWhiteSpace(status) ? "/pedidos" : $"/pedidos?status={status}";
        var resposta = await _cliente.GetAsync(rota);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var pedidos = await resposta.Content.ReadFromJsonAsync<List<PedidoDto>>(Json);
        Assert.NotNull(pedidos);
        return pedidos;
    }

    private static async Task<PedidoDto> LerPedidoAsync(HttpResponseMessage resposta)
    {
        var pedido = await resposta.Content.ReadFromJsonAsync<PedidoDto>(Json);
        Assert.NotNull(pedido);
        return pedido;
    }

    private static async Task<ErroDto> LerErroAsync(HttpResponseMessage resposta)
    {
        var erro = await resposta.Content.ReadFromJsonAsync<ErroDto>(Json);
        Assert.NotNull(erro);
        return erro;
    }

    private sealed record PedidoDto(string Id, string Status, List<ProdutoDto> Produtos);

    private sealed record ProdutoDto(string Id, string Descricao);

    private sealed record ErroDto(string Mensagem);
}
