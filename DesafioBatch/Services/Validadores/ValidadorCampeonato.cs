namespace DesafioBatch.Services.Validadores;

// Filtro de regra de negócio: só processa clubes que competem nas Séries A ou B.
// Clubes em outras divisões ou sem campeonato definido são sumariamente rejeitados.
// Internamente usa um HashSet para busca O(1) do campeonato permitido.
public static class ValidadorCampeonato
{
    // Conjunto fixo de campeonatos aceitos. Se no futuro precisar incluir
    // Série C, D ou outras ligas, basta adicionar itens a este HashSet.
    private static readonly HashSet<string> _campeonatosPermitidos = new()
    {
        "SERIE A",
        "SERIE B"
    };

    // Retorna true se o campeonato for "SERIE A" ou "SERIE B" (case-insensitive).
    // Null ou vazio retorna false.
    //
    // ToUpperInvariant() é usado em vez de ToUpper() para evitar comportamentos
    // dependentes da cultura do sistema operacional (ex: 'i' turco).
    public static bool EhValido(string? campeonato)
    {
        if (string.IsNullOrWhiteSpace(campeonato))
            return false;

        return _campeonatosPermitidos.Contains(campeonato.ToUpperInvariant());
    }
}