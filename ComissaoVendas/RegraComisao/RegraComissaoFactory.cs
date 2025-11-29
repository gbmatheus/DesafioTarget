namespace ComissaoVendas.RegraComisao;

internal class RegraComissaoFactory
{
    public static IRegraComissao ObterRegra(decimal valor)
    {
        if (valor >= 500)
            return new RegraComissao5Percentual();
        if (valor >= 100 && valor < 500)
            return new RegraComisao1Percentual();
        else
            return new RegraSemComisao();
    }
}
