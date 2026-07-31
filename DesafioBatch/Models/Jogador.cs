using System.Text.Json.Serialization;
using DesafioBatch.Services.Formatadores;

namespace DesafioBatch.Models;

// Modelo de domínio que representa um jogador de futebol.
// Cada jogador pertence a um Clube (relacionamento N:1 via IdClube).
// IdClube não vem do JSON — é injetado pelo ParserJSON durante o parse.
public class Jogador
{
    // "player_id" no JSON — identificador único do jogador (ex: "SCCP-10")
    [JsonPropertyName("player_id")]
    public string Id { get; set; } = string.Empty;

    // "name" no JSON — nome completo do jogador
    [JsonPropertyName("name")]
    public string Nome { get; set; } = string.Empty;

    // "age" no JSON — idade em anos
    [JsonPropertyName("age")]
    public int Idade { get; set; }

    // "goals" no JSON — total de gols marcados
    [JsonPropertyName("goals")]
    public int Gols { get; set; }

    // "debut_date" no JSON — data de estreia no formato yyyy-MM-dd
    [JsonPropertyName("debut_date")]
    public string DataEstreia { get; set; } = string.Empty;

    // "position" no JSON — posição tática (ex: "Meia", "Atacante")
    [JsonPropertyName("position")]
    public string Posicao { get; set; } = string.Empty;

    // "shirt_number" no JSON — número da camisa
    [JsonPropertyName("shirt_number")]
    public int NumeroCamisa { get; set; }

    // Chave estrangeira que referencia o Clube ao qual o jogador pertence.
    // Este campo NÃO vem do JSON — é preenchido pelo ParserJSON durante
    // a propagação do club_id do clube-pai para todos os seus jogadores.
    public string IdClube { get; set; } = string.Empty;

    // Converte os dados do jogador em um dicionário chave=coluna, valor=dado formatado.
    // IdClube aparece como primeiro campo para facilitar joins/referência cruzada.
    public Dictionary<string, object> ToCsvRow()
    {
        return new Dictionary<string, object>
        {
            ["Id do Clube"] = IdClube,
            ["Id do Jogador"] = Id,
            ["Nome"] = Nome,
            ["Idade"] = Idade,
            ["Gols"] = Gols,
            ["Data de Estreia"] = FormatadorData.Formatar(DataEstreia),
            ["Posição"] = Posicao,
            ["Número da Camisa"] = NumeroCamisa
        };
    }
}