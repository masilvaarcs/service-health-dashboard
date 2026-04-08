<#
.SYNOPSIS
    Gera SHOWCASE.html e Portfolio_LinkedIn.html para o Service Health Dashboard.
    Execute após colocar os screenshots em ../images/ (veja images/README.md).

.EXAMPLE
    .\Generate-Showcase.ps1
#>

$ErrorActionPreference = "Stop"

$scriptRoot   = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot  = Split-Path -Parent $scriptRoot
$mainScript   = "c:\__DEV__\__Projetos_2026\AnaliseRepositoriosGitHub\RepositoriosGitHub\copilot-prompts-private\prompts\showcase\Generate-Showcase.ps1"

if (-not (Test-Path $mainScript)) {
    Write-Error "Script principal nao encontrado: $mainScript"
    exit 1
}

& $mainScript `
    -ProjectPath        $projectRoot `
    -ProjectName        "Service Health Dashboard" `
    -ProjectDescription "Monitor de saúde em tempo real para APIs públicas brasileiras — Blazor Server, SignalR e SQLite." `
    -AccentColor        "#0078D4" `
    -SecondaryColor     "#00BCF2" `
    -RepoUrls @(
        @{ Name = "service-health-dashboard"; Url = "https://github.com/masilvaarcs/service-health-dashboard"; Description = "Repositório principal" }
    ) `
    -TechStack @(".NET 10", "Blazor Server", "SignalR", "Entity Framework Core", "SQLite", "Bootstrap 5", "xUnit") `
    -KPIs @(
        @{ Value = "10";  Label = "APIs Monitoradas" },
        @{ Value = "18";  Label = "Testes Passando" },
        @{ Value = "RT";  Label = "Real-Time SignalR" },
        @{ Value = "PaaS"; Label = "Conceito Demonstrado" }
    ) `
    -Screenshots @(
        @{ File = "img01.png"; Tag = "Dashboard";    Title = "Painel Geral";             Desc = "Visão geral de 10 APIs brasileiras com status em tempo real";        ClipStyle = "a" },
        @{ File = "img02.png"; Tag = "KPIs";         Title = "Cards de Resumo";          Desc = "Total de APIs, online, degradadas e offline em destaque";            ClipStyle = "b" },
        @{ File = "img03.png"; Tag = "Filtro";       Title = "Filtro por Categoria";     Desc = "Filtro ativo por categoria — CEP, CNPJ, IBGE, Bancos, Câmbio";      ClipStyle = "c" },
        @{ File = "img04.png"; Tag = "Latência";     Title = "Sparkline de Latência";    Desc = "Mini gráfico de barras com histórico de latência por API";           ClipStyle = "d" },
        @{ File = "img05.png"; Tag = "Real-Time";    Title = "Atualização via SignalR";  Desc = "Dashboard refreshado automaticamente sem reload da página";           ClipStyle = "e" }
    ) `
    -Features @(
        @{
            Image   = "img01.png"
            Title   = "Monitoramento em Tempo Real"
            Desc    = "Cada API é verificada em intervalos configuráveis (60s a 300s). Os resultados chegam via SignalR diretamente ao browser sem necessidade de reload — padrão PaaS com Background Services."
            Tags    = @("SignalR", "IHostedService", "Blazor Server")
            Reverse = $false
        },
        @{
            Image   = "img03.png"
            Title   = "Métricas e Histórico Persistido"
            Desc    = "Entity Framework Core com SQLite persiste o histórico de todas as verificações. Latência atual, uptime 24h e latência média calculados automaticamente."
            Tags    = @("EF Core", "SQLite", "LINQ", "Cascade Delete")
            Reverse = $true
        }
    ) `
    -Challenges @(
        @{ Title = "Background Service sem travar a UI";       Desc = "IHostedService executando verificações paralelas sem bloquear o servidor Blazor — controlado por CancellationToken e semáforos." },
        @{ Title = "SignalR + Blazor Server sem conflito";     Desc = "Hub SignalR separado do circuito Blazor para evitar deadlocks em updates concorrentes de múltiplos clients." },
        @{ Title = "SQLite com concorrência de escrita";       Desc = "WAL mode ativado para suportar reads simultâneos durante writes do background worker sem lock contention." },
        @{ Title = "Sparkline puro em Bootstrap";              Desc = "Mini gráfico de barras construído com divs estilizados — sem dependência de charting library externa." }
    ) `
    -ClosingQuote "Monitorar é prevenir. Cada latência captada em tempo real é um problema resolvido antes de virar incidente." `
    -PortfolioSlug "BrApiMonitor" `
    -UpdateReadme $true
