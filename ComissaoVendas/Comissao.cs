using ComissaoVendas.RegraComisao;
using ComissaoVendas.Util;

namespace ComissaoVendas;

public class Comissao
{
    public static void Executar()
    {

        string caminhoBase = AppDomain.CurrentDomain.BaseDirectory;
        var registros = LeituraJson<RegistrosVendas>.JsonParaObjeto(Path.Combine(caminhoBase, "vendas.json"));

        Dictionary<string, decimal> vendedores = new Dictionary<string, decimal>();

        registros.vendas.ForEach(venda =>
        {
            if (!vendedores.ContainsKey(venda.vendedor))
                vendedores.Add(venda.vendedor, 0);

            var regra = RegraComissaoFactory.ObterRegra(venda.valor);
            vendedores[venda.vendedor] += regra.CalculaComissao(venda.valor);
        });

        Console.WriteLine("Comissão dos vendendores " + string.Join('\n', vendedores.Keys.Select(
            key => $"{key} comissão de {vendedores[key].ValorMonetarioBRL()}").ToList()));
    }
}

public class Venda
{
    public string vendedor { get; set; } = string.Empty;
    public decimal valor { get; set; }
}

public class RegistrosVendas
{
    public List<Venda> vendas { get; set; } = new List<Venda>();
}


