namespace DesafioBatch.Services.Formatadores;

// Converte uma lista de strings (cores oficiais do clube) em uma única string
// onde cada cor é separada pelo caractere pipe (|).
// Cores nulas, vazias ou só com espaços são filtradas automaticamente.
//
// Exemplo: ["azul","branco",null] → "azul|branco"
public static class FormatadorCores
{
    // cores: lista de strings (pode ser null)
    // Retorna string separada por "|" ou string.Empty se lista vazia/nula
    public static string Formatar(List<string>? cores)
    {
        // Se a lista é null ou tem zero elementos, retorna vazio imediatamente
        if (cores == null || cores.Count == 0)
            return string.Empty;

        // Filtra cores inválidas (nulas, vazias, só espaços) e aplica Trim()
        var coresValidas = cores
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .ToList();

        // Se depois do filtro nada sobrou, retorna vazio
        return coresValidas.Any() ? string.Join("|", coresValidas) : string.Empty;
    }
}