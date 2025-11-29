using System.Text;
using System.Text.Json;

namespace MovimentacaoEstoque.Util;

public static class LeituraJson<T>
{
    public static T JsonParaObjeto(string caminhoArquivo)
    {
        var texto = File.ReadAllText(caminhoArquivo, encoding: Encoding.UTF8);
        if(string.IsNullOrWhiteSpace(texto))
            throw new InvalidOperationException("Arquivo JSON vazio");

        var objeto = JsonSerializer.Deserialize<T>(texto);
        if (objeto is null)
            throw new InvalidOperationException("Erro ao deserializar JSON");

        return objeto;
    }
}
