using MovimentacaoEstoque.Util;

namespace MovimentacaoEstoque;

public class MovimentacaoEstoque
{
    public static void Executar(Movimentacao movimentacao)
    {
        string caminhoBase = AppDomain.CurrentDomain.BaseDirectory;
        var estoque = LeituraJson<Estoque>.JsonParaObjeto(Path.Combine(caminhoBase, "estoque.json"));
        estoque.AdicionarMovimentacaoAoHistorico(movimentacao);

        Console.WriteLine(movimentacao.Detalhar());
        
        var produto = estoque.ObterProdutorMovimentado(movimentacao.CodigoProduto);
        if (produto is null)
            Console.Error.WriteLine("Produto não encontrado");

        Console.WriteLine(produto!.Detalhar());
    }
}

public enum Operacao
{
    Entrada, Saida
}

public class Movimentacao
{
    public Guid Id { get; private set; }
    public Operacao Operacao { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }
    public int CodigoProduto { get; private set; }
    public int QuantidadeProduto { get; private set; }

    public Movimentacao(Operacao operacao, int codigoProduto, int quantidadeProduto, string descricao = "")
    {
        Id = Guid.NewGuid();
        DataCriacao = DateTime.UtcNow;

        Operacao = operacao;
        Descricao = descricao;
        CodigoProduto = codigoProduto;
        QuantidadeProduto = quantidadeProduto;
    }

    public string Detalhar()
    {
        return @$"{Environment.NewLine}Detalhe Movimentação
Id: {Id}
Data/Hora: {DataCriacao:dd/MM/yyyy, HH:mm:ss}
Operação: {Operacao.ToString()}
Descrição: {Descricao}
Código Produto: {CodigoProduto}
Quantidade: {QuantidadeProduto}
";
    }
}

internal class Produto
{
    public int codigoProduto { get; set; }
    public string descricaoProduto { get; set; } = string.Empty;
    public int estoque { get; set; }

    public void AumentarEstoque(int quantidade)
    {
        estoque += quantidade;
    }

    public void ReduzirEstoque(int quantidade)
    {
        if(estoque < quantidade)
        {
            Console.Error.WriteLine("Não há quantidade em estoque");
            return;
        }
        estoque -= quantidade;
    }

    public string Detalhar()
    {
        return @$"{Environment.NewLine}Detalhe Produto
Código: {codigoProduto}
Descrição: {descricaoProduto}
Estoque: {estoque}
";
    }

}

internal class Estoque
{
    public List<Produto> estoque { get; set; } = new List<Produto>();
    public List<Movimentacao> HistoricoMovimentacao { get; private set; } = new List<Movimentacao>();

    public void AdicionarMovimentacaoAoHistorico(Movimentacao movimentacao)
    {
        bool isEntrada = movimentacao.Operacao == Operacao.Entrada;
        bool isSaida = movimentacao.Operacao == Operacao.Saida;

        var produto = estoque.FirstOrDefault(p => p.codigoProduto == movimentacao.CodigoProduto);
        if (produto is null)
            return;

        if (isEntrada)
            produto.AumentarEstoque(movimentacao.QuantidadeProduto);
        else if (isSaida)
            produto.ReduzirEstoque(movimentacao.QuantidadeProduto);
        else
            return;

        HistoricoMovimentacao.Add(movimentacao);
    }

    public Produto? ObterProdutorMovimentado(int CodigoProduto)
    {
        var produto = estoque.FirstOrDefault(p => p.codigoProduto == CodigoProduto);
        return produto;
    }
}
