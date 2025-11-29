namespace ComissaoVendas.RegraComisao;

internal class RegraComisao1Percentual : IRegraComissao
{
    private const decimal COMISSAO = 0.01m;

    public decimal CalculaComissao(decimal valor)
    {
        return valor * COMISSAO;
    }
}
