using System.Text.Json.Serialization;
using DesafioBatch.Services.Formatadores;

namespace DesafioBatch.Models;

// Modelo de domínio que representa um clube de futebol.
// Cada propriedade mapeia um campo do JSON de entrada via [JsonPropertyName].
// O método ToCsvRow() converte o objeto para o formato esperado pelo EscritorCSV.
public class Clube
{
    // "club_id" no JSON — código único do clube (ex: "SCCP")
    [JsonPropertyName("club_id")]
    public string Id { get; set; } = string.Empty;

    // "name" no JSON — nome oficial completo do clube
    [JsonPropertyName("name")]
    public string Nome { get; set; } = string.Empty;

    // "championship" no JSON — campeonato/disputa (validado pelo ValidadorCampeonato)
    [JsonPropertyName("championship")]
    public string Campeonato { get; set; } = string.Empty;

    // "founding_date" no JSON — data de fundação no formato yyyy-MM-dd
    [JsonPropertyName("founding_date")]
    public string DataFundacao { get; set; } = string.Empty;

    // "city" no JSON — cidade sede
    [JsonPropertyName("city")]
    public string Cidade { get; set; } = string.Empty;

    // "state" no JSON — sigla da UF (ex: "SP")
    [JsonPropertyName("state")]
    public string Estado { get; set; } = string.Empty;

    // "country" no JSON — país de origem
    [JsonPropertyName("country")]
    public string Pais { get; set; } = string.Empty;

    // "stadium" no JSON — nome do estádio
    [JsonPropertyName("stadium")]
    public string Estadio { get; set; } = string.Empty;

    // "president" no JSON — nome do presidente/dirigente
    [JsonPropertyName("president")]
    public string Presidente { get; set; } = string.Empty;

    // "nickname" no JSON — apelido do clube (nullable, pode ser null)
    [JsonPropertyName("nickname")]
    public string? Apelido { get; set; }

    // "colors" no JSON — lista de cores oficiais (ex: ["preto","branco"])
    [JsonPropertyName("colors")]
    public List<string> Cores { get; set; } = new();

    // "players" no JSON — array de jogadores vinculados ao clube (relacionamento 1:N)
    [JsonPropertyName("players")]
    public List<Jogador> Jogadores { get; set; } = new();

    // Converte os dados do clube em um dicionário chave=coluna, valor=dado formatado.
    // É chamado pelo ProcessadorBatch para montar cada linha do CSV de clubes.
    // Aplica os formatadores de data e cores neste momento (não no parse).
    public Dictionary<string, object> ToCsvRow()
    {
        return new Dictionary<string, object>
        {
            ["Id do Clube"] = Id,
            ["Nome"] = Nome,
            ["Campeonato"] = Campeonato,
            ["Data de Fundação"] = FormatadorData.Formatar(DataFundacao),
            ["Cidade"] = Cidade,
            ["Estado"] = Estado,
            ["País"] = Pais,
            ["Estádio"] = Estadio,
            ["Presidente"] = Presidente,
            ["Apelido"] = Apelido ?? string.Empty,
            ["Cores"] = FormatadorCores.Formatar(Cores)
        };
    }
}