namespace ComissaoVendas.RegraComisao;

internal class RegraComissao5Percentual : IRegraComissao
{
    private const decimal COMISSAO = 0.05m;

    public decimal CalculaComissao(decimal valor)
    {
        return valor * COMISSAO;
    }
}
