namespace CalculaJuros;

internal class CalculaJurosDiarioDeDoisEMeioPercentual
{
    private const decimal JUROS = 0.025m;

    public static decimal Executar(DateTime vencimento, decimal valor)
    {
        if (vencimento < DateTime.Today)
            throw new ArgumentException("A data de vencimento é anterior à data de hoje");
        var diasDiferentes = Convert.ToInt32((vencimento.Date - DateTime.Today).TotalDays);
        decimal novoValor = valor + (valor * JUROS * diasDiferentes);

        Console.WriteLine("Valor atualizado: " + novoValor.ValorMonetarioBRL());
        return novoValor;
    }
}
