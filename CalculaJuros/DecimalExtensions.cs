using System.Globalization;

namespace CalculaJuros;

internal static class DecimalExtensions
{
    public static string ValorMonetarioBRL(this decimal d)
    {
        return d.ToString("C", new CultureInfo("pt-BR"));
    }
}
