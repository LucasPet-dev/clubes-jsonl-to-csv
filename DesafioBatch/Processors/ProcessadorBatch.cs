using System.Text;
using DesafioBatch.Models;
using DesafioBatch.Services.Parsers;
using DesafioBatch.Services.Writers;
using DesafioBatch.Utils;

namespace DesafioBatch.Processors;

// Orquestrador principal do batch.
// Fluxo completo:
//   1. Abre o arquivo JSONL com StreamReader (UTF-8)
//   2. Lê linha a linha
//   3. Para cada linha, chama ProcessarLinha() → ParserJSON.ParseClube()
//   4. Acumula clubes e jogadores (planificados) em listas separadas
//   5. Gera clubs.csv e players.csv via EscritorCSV
//   6. Exibe resumo estatístico no console
public class ProcessadorBatch
{
    // Colunas do arquivo clubs.csv — a ordem define a ordem das colunas
    private static readonly List<string> _cabecalhosClubes = new()
    {
        "Id do Clube", "Nome", "Campeonato", "Data de Fundação",
        "Cidade", "Estado", "País", "Estádio", "Presidente",
        "Apelido", "Cores"
    };

    // Colunas do arquivo players.csv — Id do Clube em primeiro como FK
    private static readonly List<string> _cabecalhosJogadores = new()
    {
        "Id do Clube", "Id do Jogador", "Nome", "Idade",
        "Gols", "Data de Estreia", "Posição", "Número da Camisa"
    };

    private readonly string _arquivoEntrada;    // Caminho do JSONL de entrada
    private readonly string _pastaSaida;         // Diretório onde os CSVs serão escritos
    private readonly Estatisticas _estatisticas;  // Acumulador de contadores de processamento

    // Construtor: define caminhos e inicializa o objeto de estatísticas
    public ProcessadorBatch(string arquivoEntrada, string pastaSaida = "output")
    {
        _arquivoEntrada = arquivoEntrada;
        _pastaSaida = pastaSaida;
        _estatisticas = new Estatisticas();
    }

    // Executa o processamento completo
    public void Processar()
    {
        Console.WriteLine($"\n Processando: {_arquivoEntrada}");
        Console.WriteLine("-".PadRight(50, '-'));

        // Listas separadas porque geramos dois CSVs distintos
        var clubes = new List<Clube>();
        var jogadores = new List<Jogador>();

        try
        {
            // StreamReader com UTF-8 evita perda de acentos/ç/emojis nos nomes
            using var reader = new StreamReader(_arquivoEntrada, Encoding.UTF8);
            string? linha;
            int numeroLinha = 0;

            // Lê cada linha do arquivo (cada linha == um objeto JSON de clube)
            while ((linha = reader.ReadLine()) != null)
            {
                // Contagem local para logs
                numeroLinha++;
                _estatisticas.TotalLinhas++;

                var clube = ProcessarLinha(linha, numeroLinha);

                if (clube != null)
                {
                    // Clube aceito → acumula na lista de clubes
                    clubes.Add(clube);

                    // Planificação (flatten): empurra todos os jogadores
                    // deste clube para a lista global de jogadores
                    jogadores.AddRange(clube.Jogadores);

                    // Incrementa os contadores de sucesso
                    _estatisticas.ClubesProcessados++;
                    _estatisticas.JogadoresProcessados += clube.Jogadores.Count;

                    Console.WriteLine($"   Clube {clube.Id} processado ({clube.Jogadores.Count} jogadores)");
                }
            }

            // Gera os dois arquivos CSV com os dados acumulados
            GerarCSVs(clubes, jogadores);

            // Mostra o resumo de processamento
            _estatisticas.Exibir();

            Console.WriteLine("\n PROCESSAMENTO CONCLUÍDO!");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($" Arquivo não encontrado: {_arquivoEntrada}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Erro crítico: {ex.Message}");
            throw;
        }
    }

    // Tenta converter uma linha de texto em um objeto Clube válido.
    // Retorna null se a linha for inválida (erro de parse, sem ID, campeonato rejeitado).
    // O número da linha só é usado em mensagens de log de erro.
    private Clube? ProcessarLinha(string linha, int numeroLinha)
    {
        try
        {
            // Remove espaços/quebras do começo e fim da string
            linha = linha.Trim();

            // Ignora linhas em branco (arquivo pode ter espaçamento entre registros)
            if (string.IsNullOrEmpty(linha))
            {
                Console.WriteLine($"   Linha {numeroLinha}: vazia - ignorada");
                _estatisticas.Erros++;
                return null;
            }

            // Delegate o parse e validação para o ParserJSON (static class)
            var clube = ParserJSON.ParseClube(linha, out var erro);

            if (clube == null)
            {
                Console.WriteLine($"   Linha {numeroLinha}: {erro}");
                _estatisticas.Erros++;
                return null;
            }

            return clube;
        }
        catch (Exception ex)
        {
            // Catch de segurança: qualquer exceção que tenha escapado do ParserJSON
            // não interrompe o processamento das próximas linhas
            Console.WriteLine($"   Linha {numeroLinha}: erro inesperado - {ex.Message}");
            _estatisticas.Erros++;
            return null;
        }
    }

    // Converte as listas de Clube/Jogador em dicionários e escreve os CSVs no disco
    private void GerarCSVs(List<Clube> clubes, List<Jogador> jogadores)
    {
        // clubs.csv
        var linhasClubes = clubes.Select(c => c.ToCsvRow()).ToList();
        var caminhoClubes = Path.Combine(_pastaSaida, "clubs.csv");
        EscritorCSV.Escrever(caminhoClubes, _cabecalhosClubes, linhasClubes);

        Console.WriteLine($" clubs.csv: {linhasClubes.Count} registros");

        // players.csv
        var linhasJogadores = jogadores.Select(j => j.ToCsvRow()).ToList();
        var caminhoJogadores = Path.Combine(_pastaSaida, "players.csv");
        EscritorCSV.Escrever(caminhoJogadores, _cabecalhosJogadores, linhasJogadores);

        Console.WriteLine($" players.csv: {linhasJogadores.Count} registros");
    }
}