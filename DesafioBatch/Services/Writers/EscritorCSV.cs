using System.Text;

namespace DesafioBatch.Services.Writers;

// Responsável por gravar dados tabulares em arquivos CSV.
// Trabalha com dicionários (Dictionary<string, object>) onde:
//   - a chave é o nome da coluna
//   - o valor é o dado da célula (já formatado)
// Os cabeçalhos são informados separadamente e definem a ordem das colunas.
// Segue a RFC 4180 para escape de caracteres especiais.
public static class EscritorCSV
{
    // caminhoArquivo: destino do CSV no disco
    // cabecalhos: nomes das colunas na ordem desejada
    // linhas: lista de dicionários (um por linha de dados)
    public static void Escrever(
        string caminhoArquivo,
        List<string> cabecalhos,
        List<Dictionary<string, object>> linhas)
    {
        try
        {
            // Cria o diretório de saída se ele não existir
            var diretorio = Path.GetDirectoryName(caminhoArquivo);
            if (!string.IsNullOrEmpty(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            // StreamWriter com append=false (sobrescreve o arquivo se existir)
            using var writer = new StreamWriter(caminhoArquivo, false, Encoding.UTF8);

            // Escreve a linha de cabeçalho (nomes das colunas separados por vírgula)
            writer.WriteLine(string.Join(",", cabecalhos));

            // Para cada linha de dados, extrai os valores na ordem dos cabeçalhos
            // e aplica o escape CSV (RFC 4180) antes de escrever
            foreach (var linha in linhas)
            {
                var valores = cabecalhos.Select(cabecalho =>
                {
                    // Se a coluna não existir no dicionário, usa string vazia
                    var valor = linha.GetValueOrDefault(cabecalho)?.ToString() ?? string.Empty;
                    return EscapeCSV(valor);
                });

                writer.WriteLine(string.Join(",", valores));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Erro ao escrever {caminhoArquivo}: {ex.Message}");
            throw;
        }
    }

    // Aplica escape CSV seguindo a RFC 4180:
    //   - Se o valor contém vírgula, aspas duplas ou quebra de linha,
    //     envolve o valor inteiro entre aspas duplas
    //   - Aspas duplas internas são duplicadas ("" vira """")
    // Isso garante que o CSV seja compatível com Excel, Google Sheets, etc.
    private static string EscapeCSV(string valor)
    {
        if (string.IsNullOrEmpty(valor))
            return string.Empty;

        // Verifica se precisa de escape (contém algum caractere especial)
        if (valor.Contains(',') || valor.Contains('"') || valor.Contains('\n'))
        {
            // Duplica aspas internas antes de envolver o valor
            valor = valor.Replace("\"", "\"\"");
            return $"\"{valor}\"";
        }

        return valor;
    }
}