# Desafio Batch - Processamento de Clubes

Processa um arquivo JSONL com dados de clubes de futebol e gera dois CSVs: `clubs.csv` e `players.csv`.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Como executar
Primeiro
```bash
git clone https://github.com/LucasPet-dev/clubes-jsonl-to-csv
```
Segundo
```bash
cd clubes-jsonl-to-csv
dir
```
Terceiro
```bash
cd DesafioBatch
dir
```
Quarto (opcional)
```bash
dotnet run -- "sample_clubes (3) (1).jsonl"
```
Quinto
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

