using MovimentacaoEstoque;

Console.WriteLine(@"Tipo de Operação
[0] - Entrada
[1] - Saída");
var texto = Console.ReadLine();
var operacao = (Operacao)Convert.ToInt32(texto);

Console.WriteLine("\nCódigo do produto:");
texto = Console.ReadLine();
var codigoProduto = Convert.ToInt32(texto);

Console.WriteLine("\nQuantidade:");
texto = Console.ReadLine();
var quantidade = Convert.ToInt32(texto);

Console.WriteLine("\nDescrição:");
texto = Console.ReadLine();
var descricao = texto;

var movimentacao = new Movimentacao(operacao, codigoProduto, quantidade, descricao);
MovimentacaoEstoque.MovimentacaoEstoque.Executar(movimentacao);
