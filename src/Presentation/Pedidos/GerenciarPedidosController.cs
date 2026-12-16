using Application.Help;
using Application.Pedidos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Presentation.Erros;

namespace Presentation.Pedidos;

/// <summary>
/// Expõe as operações de gerenciamento de pedidos.
/// </summary>
/// <param name="listarPedidos">Consulta os pedidos sem acessar o repositório direto.</param>
/// <param name="iniciarPedido">Cria um pedido aberto.</param>
/// <param name="adicionarProduto">Inclui um produto em um pedido aberto.</param>
/// <param name="removerProduto">Retira um produto de um pedido aberto.</param>
/// <param name="fecharPedido">Fecha um pedido que já tenha produto.</param>
[ApiController]
[Route("pedidos")]
[Produces("application/json")]
public sealed class GerenciarPedidosController(
    ListarPedidos listarPedidos,
    IniciarPedido iniciarPedido,
    AdicionarProduto adicionarProduto,
    RemoverProduto removerProduto,
    FecharPedido fecharPedido) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PedidoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<IReadOnlyList<PedidoResponse>>> Listar(
        [FromQuery] string? status,
        CancellationToken cancelamento)
    {
        var filtro = InterpretadorFiltroPedidos.Interpretar(status);
        var pedidos = await listarPedidos.ExecutarAsync(filtro, cancelamento);
        return Ok(pedidos.Select(PedidoResponse.Criar).ToArray());
    }

    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<PedidoResponse>> Iniciar(CancellationToken cancelamento)
    {
        var pedido = await iniciarPedido.ExecutarAsync(cancelamento);
        return StatusCode(StatusCodes.Status201Created, PedidoResponse.Criar(pedido));
    }

    [HttpPost("{pedidoId}/produtos")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PedidoResponse>> AdicionarProduto(
        string pedidoId,
        [FromBody] AdicionarProdutoRequest? requisicao,
        CancellationToken cancelamento)
    {
        var pedido = await adicionarProduto.ExecutarAsync(pedidoId, requisicao?.Descricao, cancelamento);
        return Ok(PedidoResponse.Criar(pedido));
    }

    [HttpDelete("{pedidoId}/produtos/{produtoId}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PedidoResponse>> RemoverProduto(
        string pedidoId,
        string produtoId,
        CancellationToken cancelamento)
    {
        var pedido = await removerProduto.ExecutarAsync(pedidoId, produtoId, cancelamento);
        return Ok(PedidoResponse.Criar(pedido));
    }

    [HttpPost("{pedidoId}/fechar")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PedidoResponse>> Fechar(string pedidoId, CancellationToken cancelamento)
    {
        var pedido = await fecharPedido.ExecutarAsync(pedidoId, cancelamento);
        return Ok(PedidoResponse.Criar(pedido));
    }
}
