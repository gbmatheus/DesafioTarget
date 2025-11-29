using CalculaJuros;

Console.WriteLine("Hello, World!");

Console.WriteLine("Digite a data de vencimento, formato dia/mês/ano - (DD/MM/YYYY)");
var texto = Console.ReadLine();
var vencimento = DateTime.ParseExact(texto, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

Console.WriteLine("Digite o valor");
texto = Console.ReadLine();
var valor = Convert.ToDecimal(texto);

//CalculaJurosDiarioDeDoisEMeioPercentual.Executar(new DateTime(2032, 1, 20), 100);
CalculaJurosDiarioDeDoisEMeioPercentual.Executar(vencimento, valor);