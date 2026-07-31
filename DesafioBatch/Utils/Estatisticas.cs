namespace DesafioBatch.Utils;

// Acumulador de métricas do processamento batch.
// Mantém contadores que são incrementados ao longo da execução
// e exibidos ao final como resumo no console.
public class Estatisticas
{
    // Total de linhas lidas do arquivo JSONL (incluindo linhas ignoradas/erro)
    public int TotalLinhas { get; set; }

    // Quantos clubes foram processados com sucesso (parse + validação ok)
    public int ClubesProcessados { get; set; }

    // Total de jogadores somados de todos os clubes processados
    public int JogadoresProcessados { get; set; }

    // Quantas linhas foram rejeitadas (vazias, JSON inválido, sem ID, campeonato inválido)
    public int Erros { get; set; }

    // Imprime no console uma tabela resumo com os quatro contadores
    public void Exibir()
    {
        Console.WriteLine("\n" + "=".PadRight(50, '='));
        Console.WriteLine($">> RESUMO DO PROCESSAMENTO:");
        Console.WriteLine($"  * Total de linhas: {TotalLinhas}");
        Console.WriteLine($"  * Clubes processados: {ClubesProcessados}");
        Console.WriteLine($"  * Jogadores processados: {JogadoresProcessados}");
        Console.WriteLine($"  * Erros/Ignorados: {Erros}");
        Console.WriteLine("=".PadRight(50, '='));
    }
}