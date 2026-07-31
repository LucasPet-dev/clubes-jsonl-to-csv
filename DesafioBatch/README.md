# Desafio Batch - Processamento de Clubes

Processa um arquivo JSONL com dados de clubes de futebol e gera dois CSVs: `clubs.csv` e `players.csv`.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Como executar

```bash
dotnet run <caminho_arquivo_jsonl> [pasta_saida]
```

- `caminho_arquivo_jsonl` — **obrigatório**: arquivo de entrada no formato JSONL (uma linha por clube)
- `pasta_saida` — **opcional**: diretório onde os CSVs serão salvos (default: `output`)

### Exemplos

```bash
# Usando o arquivo de exemplo na raiz do projeto
dotnet run "sample_clubes (3) (1).jsonl"

# Especificando diretório de saída
dotnet run dados.jsonl meu_output
```

## O que o programa faz

1. Lê o arquivo JSONL linha a linha
2. Faz o parse de cada linha para um objeto `Clube` com sua lista de `Jogadores`
3. Filtra apenas clubes das Séries A e B (linhas de outros campeonatos são ignoradas)
4. Gera `clubs.csv` com os dados dos clubes
5. Gera `players.csv` com os dados dos jogadores (incluindo o ID do clube como chave estrangeira)

### Regras de negócio

| Regra | Comportamento |
|---|---|
| Série A/B | Apenas clubes com `championship = "SERIE A"` ou `"SERIE B"` são processados |
| Datas inválidas | São salvas como campo vazio no CSV |
| Cores | Lista de cores é unida com separador `\|` |
| Clubes sem jogadores | Aparecem apenas em `clubs.csv` (ex.: Avaí no sample) |
| JSON inválido | Linha é ignorada e contabilizada como erro |
| Linhas vazias | Ignoradas |

## Estrutura do projeto

```
DesafioBatch/
├── Program.cs              # Entry point, valida args e orquestra
├── Models/
│   ├── Clube.cs            # Modelo do clube com mapeamento JSON e ToCsvRow()
│   └── Jogador.cs          # Modelo do jogador com mapeamento JSON e ToCsvRow()
├── Processors/
│   └── ProcessadorBatch.cs # Lê JSONL, processa linhas, gera CSVs
├── Services/
│   ├── Parsers/
│   │   └── ParserJSON.cs   # Desserialização e validação do JSON
│   ├── Validadores/
│   │   └── ValidadorCampeonato.cs  # Valida se clube é Série A ou B
│   ├── Formatadores/
│   │   ├── IFormatador.cs        # Interface genérica para formatadores
│   │   ├── FormatadorData.cs     # Formata data para yyyy-MM-dd
│   │   └── FormatadorCores.cs    # Junta lista de cores com |
│   └── Writers/
│       └── EscritorCSV.cs        # Escreve CSV com escape RFC 4180
└── Utils/
    └── Estatisticas.cs     # Contadores e resumo do processamento
```

## Arquivos de saída

### clubs.csv

| Coluna | Descrição |
|---|---|
| Id do Clube | Identificador único |
| Nome | Nome do clube |
| Campeonato | Série A ou B |
| Data de Fundação | `yyyy-MM-dd` ou vazio |
| Cidade | Cidade sede |
| Estado | UF |
| País | País |
| Estádio | Estádio principal |
| Presidente | Presidente |
| Apelido | Apelido (pode ser vazio) |
| Cores | Cores separadas por `\|` |

### players.csv

| Coluna | Descrição |
|---|---|
| Id do Clube | FK para clubs.csv |
| Id do Jogador | Identificador único |
| Nome | Nome do jogador |
| Idade | Idade |
| Gols | Número de gols |
| Data de Estreia | `yyyy-MM-dd` ou vazio |
| Posição | Posição em campo |
| Número da Camisa | Número da camisa |

### Uso da IA
- A mesma foi usada para apenas elaborar a estrutura do projeto (Organização de pastas, e regras)
- Todo o código projeto foi usado do conhecimento ao qual ja tenho na elaboração do
  código e suas funcionalidades, mantive princípios SOLID / Clean code.

- CHAT / PERGUNTAS DIRETAS E OVJETIVAS FEITAS:

#DEV:

    Tenho um formatador estático que pega uma lista de cores e transforma em string separada por pipe (|), mas agora surgiu a necessidade de criar outros formatadores similares (para datas, números, etc.), pensei em criar uma interface genérica IFormatador<T> pra padronizar, mas tô na dúvida se já devo aplicar isso no formatador de cores ou se deixo ele como está e crio a interface só pros novos. qual o melhor caminho?

#IA:

    O ideal é refatorar o existente para usar a interface, senão você vai ter dois padrões convivendo no código. A interface genérica dá mais flexibilidade e facilita injeção de dependência depois.

    Sugiro algo assim:

    csharp
    public interface IFormatador<T>
    {
        string Formatar(T valor);
    }
    E aí você implementa no FormatadorCores:

    csharp
    public class FormatadorCores : IFormatador<List<string>?>
    {
        public string Formatar(List<string>? cores)
        {
            // mesma lógica que você já tem
        }
    }

    Precisa de algo mais ?
    Posso sugerir outras melhorias em seu código se desejar.

#DEV: 

    Já tenho o FormatadorCores como classe estática, agora vou precisar de formatadores pra data e pra número, vale a pena eu extrair uma interface IFormatador<T> com método string Formatar(T valor) e aplicá-la nos três?

#IA: 
    
    Sim. Se você deixar o de cores estático e os novos usarem interface, vai conviver com dois padrões no mesmo projeto — piora manutenção e consistência. O ideal é refatorar o 
    FormatadorCores pra implementar a interface também.

#DEV: 

    Certo, quanto ao FormatadorData — ele atualmente usa ParseExact com yyyy-MM-dd e retorna vazio se falhar, na interface, T seria string?

#IA: 
    
    Isso. FormatadorData : IFormatador<string?> resolve esse caso. A entrada é uma string? representando uma data e a saída formatada também é string — ou vazia quando inválida.

#DEV: 

    Mas a interface genérica instancia um novo formato quando chamar new FormatadorData().Formatar(data) para cada linha, um formatador estático, com o método estático, evita isso. Vale a pena a troca por instanciação?

#IA: 
    
    Se instalação pra cada linha for uma preocupação, você pode registrar os formatadores como serviços singleton ou fazer a implementação como singleton privado usando public static readonly IFormatador<string> Instance.  Ou manter o método estático e, como List<string> é tratado como dado de valor, a interface genérica pode não ser necessária para todos os casos.

#DEV: 

    O ProcessadorBatch atualmente chama FormatadorData.Formatar() e FormatadorCores.Formatar() diretamente. Se eu migrar pra interface, perderia a simplicidade da chamada estática. Isso realmente valeria a penalidade?

#IA: 

    Se o benefício for só consistência estética, talvez não. A interface brilha quando você quer trocar implementações em runtime (testes mockados, DI, etc.). Se o pipeline é linear e simples, manter todos estáticos com assinatura padronizada (todas Formatar() retornando string) é suficiente e reduz overhead.

