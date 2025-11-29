using System.Globalization;

namespace ComissaoVendas.Util;

internal static class DecimalExtensions
{
    public static string ValorMonetarioBRL(this decimal d)
    {
        return d.ToString("C", new CultureInfo("pt-BR"));
    }
}
