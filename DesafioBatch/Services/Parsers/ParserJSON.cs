using System.Text.Json;
using DesafioBatch.Models;
using DesafioBatch.Services.Validadores;

namespace DesafioBatch.Services.Parsers;

// Responsável por desserializar uma string JSON (uma linha do JSONL)
// em um objeto Clube e aplicar as validações de negócio.
// Se qualquer validação falhar, retorna null e informa o motivo via out 'erro'.
// É static porque não mantém estado interno — função pura de transformação.
public static class ParserJSON
{
    // Converte uma linha JSON em um Clube populado ou null se inválida.
    // Parâmetros:
    //   jsonLine — a string bruta da linha do arquivo
    //   erro     — out: null se sucesso, mensagem descritiva se falha
    // Retorno:
    //   Clube? — objeto populado e validado, ou null
    public static Clube? ParseClube(string jsonLine, out string? erro)
    {
        erro = null;

        try
        {
            // Configuração tolerante do JsonSerializer:
            //   PropertyNameCaseInsensitive: "club_id" casa com a propriedade "Id" em C#
            //   AllowTrailingCommas: aceita vírgula extra fechando o JSON
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true
            };

            // Desserializa via reflection usando os atributos [JsonPropertyName]
            var clube = JsonSerializer.Deserialize<Clube>(jsonLine, options);

            if (clube == null)
            {
                erro = "Falha ao desserializar JSON";
                return null;
            }

            // Validação 1: clube precisa ter ID (club_id não pode ser vazio/nulo)
            if (string.IsNullOrWhiteSpace(clube.Id))
            {
                erro = "Clube sem ID";
                return null;
            }

            // Validação 2: só aceitamos clubes em Série A ou Série B
            if (!ValidadorCampeonato.EhValido(clube.Campeonato))
            {
                erro = $"Campeonato inválido: {clube.Campeonato}";
                return null;
            }

            // Propagação de chave estrangeira: cada jogador herda o club_id do clube-pai.
            // Isso é feito aqui porque o JSON do jogador (dentro do clube) não traz o club_id,
            // que está implícito. Sem isso, o CSV de jogadores não teria a coluna Id do Clube.
            foreach (var jogador in clube.Jogadores)
            {
                jogador.IdClube = clube.Id;
            }

            return clube;
        }
        catch (JsonException ex)
        {
            // JSON malformado (ex: chave faltando aspas, colchetes não fechados)
            erro = $"Erro de JSON: {ex.Message}";
            return null;
        }
        catch (Exception ex)
        {
            // Segurança para qualquer outra exceção inesperada
            erro = $"Erro inesperado: {ex.Message}";
            return null;
        }
    }
}