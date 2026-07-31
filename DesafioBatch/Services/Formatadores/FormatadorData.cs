namespace DesafioBatch.Services.Formatadores;

// Valida e formata strings de data no padrão yyyy-MM-dd.
// Se a entrada for nula, vazia ou inválida, retorna string vazia
// (não lança exceção) para não interromper o processamento batch.
//
// Usa ParseExact (e não TryParse) para forçar o formato exato.
// CultureInfo.InvariantCulture impede que o formato varie conforme
// o locale do sistema operacional (ex: dd/MM vs MM/dd).
public static class FormatadorData
{
    // dataStr: string representando data (ex: "1910-09-01")
    // Retorna a mesma data normalizada ou string.Empty se inválida
    public static string Formatar(string? dataStr)
    {
        if (string.IsNullOrWhiteSpace(dataStr))
            return string.Empty;

        try
        {
            var data = DateTime.ParseExact(
                dataStr,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture);

            return data.ToString("yyyy-MM-dd");
        }
        catch
        {
            // FormatException ou ArgumentNullException → campo vazio no CSV
            return string.Empty;
        }
    }
}