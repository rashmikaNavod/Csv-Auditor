# CSV Auditor

Ask questions about a bank statement from the command line. CSV Auditor reads a local CSV file, calculates income and spending, and flags transactions that may have been recorded twice.

```text
You: Which category did I spend the most on in sample_bank.csv?
Assistant: Rent (75,000.00).

You: What was my net balance?
Assistant: -16,746.00.
```

**Data privacy** — The CSV is read locally. Your questions and tool results, which can include transaction descriptions and amounts, are sent to DeepSeek through TokenRouter. Start with the included sample and keep personal statements out of Git.

## Quick start

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), Git, and a TokenRouter API key with access to the configured DeepSeek model. Run the commands below in PowerShell.

### 1. Get the project

```powershell
git clone https://github.com/rashmikaNavod/Csv-Auditor.git
cd Csv-Auditor
```

If you already have the project, open PowerShell in the folder containing `CsvAuditor.slnx`.

### 2. Configure the API key and statement folder

Save your TokenRouter key in .NET User Secrets once. The host uses the configuration name `deepseekKey`.

```powershell
dotnet user-secrets set "deepseekKey" "YOUR_TOKENROUTER_API_KEY" --project CsvAuditorHost
```

Set the approved folder for the current PowerShell session. The double underscore in `Statements__Directory` maps to `Statements:Directory` in .NET configuration.

```powershell
$env:Statements__Directory = (Resolve-Path .\ApprovedStatements).Path
```

If you prefer environment variables for both settings, use `$env:deepseekKey = "YOUR_TOKENROUTER_API_KEY"` instead of User Secrets. Environment variables take precedence. Never commit a real key.

### 3. Build and run

```powershell
dotnet build CsvAuditor.slnx -c Debug
dotnet run --project CsvAuditorHost --no-build
```

The host launches the MCP server automatically from its Debug build. When you see `You:`, include the CSV file name in your first question. Type `exit` to quit.

### Optional persistent folder setting

To avoid setting the folder in every terminal, create `CsvAuditorMcp/appsettings.Development.json` before building. Replace the example path with an existing absolute path on your machine.

```json
{
  "Statements": {
    "Directory": "C:/Projects/Csv-Auditor/ApprovedStatements"
  }
}
```

The host launch profile sets `DOTNET_ENVIRONMENT` to `Development`. The development settings file is ignored by Git. Rebuild after editing it.

## Try the sample

Use [sample_bank.csv](ApprovedStatements/sample_bank.csv) to check the answers. It contains 100 transactions.

| Question | Expected result |
| --- | ---: |
| What is my total income in sample_bank.csv? | 329,945.75 |
| How much did I spend on groceries? | 72,493.75 |
| Which category has the highest expenses? | Rent (75,000.00) |
| What are my total expenses? | 346,691.75 |
| What is my net balance? | -16,746.00 |
| How many potential duplicate groups are there? | 12 |

## CSV format

Place the file directly in the approved folder. Pass only its file name in the chat. Use these headers, dates in `yyyy-MM-dd` format, and a decimal point for amounts.

```csv
Date,Description,Category,Amount
2026-10-01,Salary,Income,85000.00
2026-10-01,House Rent,Rent,-25000.00
```

- `summarize_statement` counts positive amounts as income and negative amounts as expenses. Net balance is income minus expenses for the rows in the file. It excludes any opening balance.
- `find_duplicates` groups rows with the same date, description, and amount. Matching rows stay in the totals until you review and correct the source file.

## Tech stack and architecture

The project follows Clean Architecture principles. C# handles the calculations. The model selects tools and explains their results.

| Project | Role | Technology |
| --- | --- | --- |
| `CsvAuditorHost` | Console chat and MCP client | .NET 10, Microsoft.Extensions.AI, OpenAI .NET SDK, DeepSeek via TokenRouter |
| `CsvAuditorMcp` | Exposes the two audit tools | Model Context Protocol (MCP) C# SDK over standard input/output |
| `CsvAuditor.Application` | Calculates totals and groups duplicates | C# LINQ, interfaces and DTOs |
| `CsvAuditor.Domain` | Defines a transaction and its income and expense rules | C#, DateOnly, decimal |
| `CsvAuditor.Infrastructure` | Validates file names and reads CSV rows | CsvHelper |
| `CsvAuditorMcp.Tests` | Test project | xUnit |

The active model and API endpoint are configured in [CsvAuditorHost/Program.cs](CsvAuditorHost/Program.cs).

## Troubleshooting

| Message | What to check |
| --- | --- |
| `API key not found` | Set `deepseekKey` for the host project or in the current terminal. |
| `Invalid Statements:Directory configuration.` | Run the folder command again from the solution root. Check that the directory exists. |
| `MCP Server DLL not found.` | Build the full solution in Debug before starting the host. |
| `Statement not found.` | Check that the file is directly inside the approved folder and include the `.csv` extension. |
