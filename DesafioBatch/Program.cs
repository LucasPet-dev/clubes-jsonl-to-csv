using DesafioBatch.Processors;

namespace DesafioBatch;

// Ponto de entrada da aplicação console.
// Recebe via linha de comando o caminho do arquivo JSONL de entrada
// e (opcionalmente) a pasta onde os CSVs serão gerados.
// Se nenhum argumento for passado, exibe o help de uso.
class Program
{
    static void Main(string[] args)
    {
        // O primeiro argumento é obrigatório: caminho do arquivo JSONL
        if (args.Length < 1)
        {
            ExibirAjuda();
            return;
        }

        var arquivoEntrada = args[0];
        // Segundo argumento opcional: pasta de saída (default "output")
        var pastaSaida = args.Length > 1 ? args[1] : "output";

        // Se o arquivo informado não existir no disco, aborta com código de erro
        if (!File.Exists(arquivoEntrada))
        {
            Console.WriteLine($"Arquivo não encontrado: {arquivoEntrada}");
            Environment.Exit(1);
        }

        try
        {
            // Instancia o orquestrador do batch e dispara o processamento
            var processador = new ProcessadorBatch(arquivoEntrada, pastaSaida);
            processador.Processar();
        }
        catch (Exception ex)
        {
            // Erro fatal capturado para evitar stacktrace poluído no console
            Console.WriteLine($"\n Falha no processamento: {ex.Message}");
            Environment.Exit(1);
        }
    }

    // Exibe banner de ajuda com sintaxe, exemplos e notas sobre o processamento
    static void ExibirAjuda()
    {
        Console.WriteLine("\n" + "=".PadRight(60, '='));
        Console.WriteLine("DESAFIO BATCH - PROCESSAMENTO DE CLUBES");
        Console.WriteLine("=".PadRight(60, '='));
        Console.WriteLine("\n USO:");
        Console.WriteLine("  dotnet run <arquivo_jsonl> [pasta_saida]");
        Console.WriteLine("\n EXEMPLOS:");
        Console.WriteLine("  dotnet run sample_clubes.jsonl");
        Console.WriteLine("  dotnet run dados.jsonl output");
        Console.WriteLine("\n SAÍDA:");
        Console.WriteLine("  - clubs.csv   (dados dos clubes)");
        Console.WriteLine("  - players.csv (dados dos jogadores)");
        Console.WriteLine("\n OBSERVAÇÕES:");
        Console.WriteLine("  • Apenas clubes da Série A e B são processados");
        Console.WriteLine("  • Clubes sem jogadores aparecem apenas em clubs.csv");
        Console.WriteLine("  • Datas inválidas são salvas como campo vazio");
        Console.WriteLine("  • Cores são unidas com separador '|'");
        Console.WriteLine("=".PadRight(60, '='));
    }
}