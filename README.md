# Defafio Target

## Descrição do Desafio

[**Clique aqui**](https://github.com/gbmatheus/DesafioTarget/tree/main?tab=readme-ov-file#desafio)

## Primeiros Passos

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Instalação e Execução

1. **Clone o repositório:**

   ```bash
   git clone https://github.com/gbmatheus/PhoneBook.git
   cd DesafioTarget
   ```

2. **Navegue até o diretório do projeto:**
   Cada pasta possui um Program.cs próprio, portanto você pode executar qualquer projeto diretamente

   ```bash
   # Exemplo
   cd CalculaJuros
   ```

3. **Execute a aplicação:**

   ```bash
   dotnet run
   ```

## Estrutura do Projeto

```
.
├── DesafioTarget.sln
├── CalculaJuros
│   ├── CalculaJurosDiarioDeDoisEMeioPercentual.cs  # Lógica principal referente ao cáculo do juros
│   ├── DecimalExtensions.cs
│   └── Program.cs                                  # Ponto de entrada da aplicação
├── ComissaoVendas
│   ├── RegraComisao
│   │   ├── IRegraComissao.cs                       # Interface para todas as estratégias
│   │   ├── RegraComisao1Percentual.cs              # Estratégia de comissão de 1%
│   │   ├── RegraComissao5Percentual.cs             # Estratégia de comissão de 5%
│   │   ├── RegraSemComisao.cs                      # Ponto de entrada da aplicação
│   │   └── RegraComissaoFactory.cs                 # Fábrica que escolhe dinamicamente a regra
│   ├── Util
│   │   ├── DecimalExtensions.cs
│   │   └── LeituraJson.cs                          # Realiza leitura e desserialização de arquivos JSON
│   ├── vendas.json                                 # Lógica principal referente ao processamento de comissão
│   ├── Comissao.cs                                 # Lógica principal referente ao processamento de comissão
│   └── Program.cs                                  # Ponto de entrada da aplicação
└── MovimentacaoEstoque
    ├── Util
    │   ├── DecimalExtensions.cs
    │   └── LeituraJson.cs                          # Realiza leitura e desserialização de arquivos JSON
    ├── estoque.json                                # Lógica principal referente às movimentações
    ├── MovimentacaoEstoque.cs                      # Lógica principal referente às movimentações
    └── Program.cs                                  # Ponto de entrada da aplicação

```

## Desafio

### Desafio 1

Considerando que o json abaixo tem registros de vendas de um time comercial, faça um programa que leia os dados e calcule a comissão de cada vendedor, seguindo a seguinte regra para cada venda:

- Vendas abaixo de R$100,00 não gera comissão
- Vendas abaixo de R$500,00 gera 1% de comissão
- A partir de R$500,00 gera 5% de comissão

```json
{
  "vendas": [
    { "vendedor": "João Silva", "valor": 1200.50 },
    { "vendedor": "João Silva", "valor": 950.75 },
    { "vendedor": "João Silva", "valor": 1800.00 },
    { "vendedor": "João Silva", "valor": 1400.30 },
    { "vendedor": "João Silva", "valor": 1100.90 },
    { "vendedor": "João Silva", "valor": 1550.00 },
    { "vendedor": "João Silva", "valor": 1700.80 },
    { "vendedor": "João Silva", "valor": 250.30 },
    { "vendedor": "João Silva", "valor": 480.75 },
    { "vendedor": "João Silva", "valor": 320.40 },    
    { "vendedor": "Maria Souza", "valor": 2100.40 },
    { "vendedor": "Maria Souza", "valor": 1350.60 },
    { "vendedor": "Maria Souza", "valor": 950.20 },
    { "vendedor": "Maria Souza", "valor": 1600.75 },
    { "vendedor": "Maria Souza", "valor": 1750.00 },
    { "vendedor": "Maria Souza", "valor": 1450.90 },
    { "vendedor": "Maria Souza", "valor": 400.50 },
    { "vendedor": "Maria Souza", "valor": 180.20 },
    { "vendedor": "Maria Souza", "valor": 90.75 },
    { "vendedor": "Carlos Oliveira", "valor": 800.50 },
    { "vendedor": "Carlos Oliveira", "valor": 1200.00 },
    { "vendedor": "Carlos Oliveira", "valor": 1950.30 },
    { "vendedor": "Carlos Oliveira", "valor": 1750.80 },
    { "vendedor": "Carlos Oliveira", "valor": 1300.60 },
    { "vendedor": "Carlos Oliveira", "valor": 300.40 },
    { "vendedor": "Carlos Oliveira", "valor": 500.00 },
    { "vendedor": "Carlos Oliveira", "valor": 125.75 },
    { "vendedor": "Ana Lima", "valor": 1000.00 },
    { "vendedor": "Ana Lima", "valor": 1100.50 },
    { "vendedor": "Ana Lima", "valor": 1250.75 },
    { "vendedor": "Ana Lima", "valor": 1400.20 },
    { "vendedor": "Ana Lima", "valor": 1550.90 },
    { "vendedor": "Ana Lima", "valor": 1650.00 },
    { "vendedor": "Ana Lima", "valor": 75.30 },
    { "vendedor": "Ana Lima", "valor": 420.90 },
    { "vendedor": "Ana Lima", "valor": 315.40 }
  ]
}
```

### Desafio 2

Faça um programa onde eu possa lançar movimentações de estoque dos produtos que estão no json abaixo, dando entrada ou saída da mercadoria no meu depósito, onde cada movimentação deve ter:
• Um número identificador único.
• Uma descrição para identificar o tipo da movimentação realizada
E que ao final da movimentação me retorne a qtde final do estoque do produto movimentado.

```json
{
 "estoque": [
  {
    "codigoProduto": 101,
    "descricaoProduto": "Caneta Azul",
    "estoque": 150
  },
  {
    "codigoProduto": 102,
    "descricaoProduto": "Caderno Universitário",
    "estoque": 75
  },
  {
    "codigoProduto": 103,
    "descricaoProduto": "Borracha Branca",
    "estoque": 200
  },
  {
    "codigoProduto": 104,
    "descricaoProduto": "Lápis Preto HB",
    "estoque": 320
  },
  {
    "codigoProduto": 105,
    "descricaoProduto": "Marcador de Texto Amarelo",
    "estoque": 90
  }
 ]
}
```

### Desafio 3

Faça um programa que a partir de um valor e de uma data de vencimento, calcule o valor dos juros na data de hoje considerando que a multa seja de 2,5% ao dia.
