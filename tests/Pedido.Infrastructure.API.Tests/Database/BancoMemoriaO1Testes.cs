using System.Diagnostics;
using Infrastructure.Database;

namespace Infrastructure.Tests.Database;

public sealed class BancoMemoriaO1Testes
{
    [Fact]
    public void DeveSalvarBuscarERemoverPorIdentificador()
    {
        var banco = new BancoMemoriaO1<Item>();
        banco.Salvar("1", new Item("1", "a"));
        banco.Salvar("2", new Item("2", "b"));
        banco.Salvar("1", new Item("1", "c"));

        Assert.Equal("c", banco.BuscarPorId("1")!.Valor);
        Assert.Equal("b", banco.BuscarPorId("2")!.Valor);
        Assert.Null(banco.BuscarPorId("3"));
        Assert.Equal(2, banco.Listar().Count);

        Assert.True(banco.Remover("2"));
        Assert.False(banco.Remover("2"));
        Assert.Null(banco.BuscarPorId("2"));
        Assert.Equal("1", Assert.Single(banco.Listar()).Id);
    }

    [Fact]
    public void BuscarPorIdDevePermanecerMaisRapidaQueVarreduraLinear()
    {
        const int quantidade = 10_000;
        const int repeticoes = 200;
        var banco = new BancoMemoriaO1<Item>();
        var lista = new List<Item>(quantidade);

        for (var indice = 0; indice < quantidade; indice++)
        {
            var item = new Item(indice.ToString(), "valor");
            banco.Salvar(item.Id, item);
            lista.Add(item);
        }

        var idAlvo = (quantidade - 1).ToString();
        Predicate<Item> buscaLinear = item => item.Id == idAlvo;

        _ = banco.BuscarPorId(idAlvo);
        _ = lista.Find(buscaLinear);

        var achadosNoBanco = 0;
        var relogio = Stopwatch.StartNew();
        for (var indice = 0; indice < repeticoes; indice++)
        {
            if (banco.BuscarPorId(idAlvo) is not null)
                achadosNoBanco++;
        }

        relogio.Stop();
        var tempoConstante = relogio.Elapsed;

        var achadosNaLista = 0;
        relogio.Restart();
        for (var indice = 0; indice < repeticoes; indice++)
        {
            if (lista.Find(buscaLinear) is not null)
                achadosNaLista++;
        }

        relogio.Stop();

        Assert.Equal(repeticoes, achadosNoBanco);
        Assert.Equal(repeticoes, achadosNaLista);
        Assert.True(
            tempoConstante.TotalMilliseconds * 8 < relogio.Elapsed.TotalMilliseconds,
            $"Busca por id levou {tempoConstante.TotalMilliseconds:F1} ms e a varredura linear levou {relogio.Elapsed.TotalMilliseconds:F1} ms.");
    }

    private sealed class Item(string id, string valor)
    {
        public string Id { get; } = id;
        public string Valor { get; } = valor;
    }
}
