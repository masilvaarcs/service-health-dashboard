# 🩺 BrApiMonitor

> **Monitor de saúde em tempo real para APIs públicas brasileiras.**
> Projeto demonstrativo de conceitos **PaaS** (Platform as a Service) com .NET 10, Blazor Server, SignalR e SQLite.

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Blazor Server](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor)
![SignalR](https://img.shields.io/badge/SignalR-Real--Time-0078D4)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?logo=sqlite)
![Status](https://img.shields.io/badge/Status-Em%20Desenvolvimento-yellow)

---

## 📋 Sobre o Projeto

O **BrApiMonitor** é um painel de monitoramento que verifica periodicamente a disponibilidade e latência de APIs públicas brasileiras, exibindo os resultados em tempo real com atualizações via WebSocket (SignalR).

### APIs Monitoradas

| # | API | Categoria | Intervalo |
|---|-----|-----------|-----------|
| 1 | ViaCEP | 📍 CEP | 60s |
| 2 | BrasilAPI CEP v2 | 📍 CEP | 60s |
| 3 | BrasilAPI CNPJ | 🏢 CNPJ | 120s |
| 4 | ReceitaWS CNPJ | 🏢 CNPJ | 180s |
| 5 | IBGE Estados | 🗺️ IBGE | 90s |
| 6 | IBGE Municípios RS | 🗺️ IBGE | 90s |
| 7 | BrasilAPI Bancos | 🏦 Bancos | 120s |
| 8 | BrasilAPI Feriados | 📅 Feriados | 300s |
| 9 | BrasilAPI DDD 51 | 📞 Telefonia | 120s |
| 10 | AwesomeAPI Câmbio USD-BRL | 💱 Câmbio | 60s |

---

## 🏗️ Arquitetura

```
┌──────────────────────────────────────────────────┐
│                BLAZOR SERVER APP                  │
│                                                   │
│  ┌────────────┐  ┌────────────┐  ┌─────────────┐ │
│  │  Dashboard  │  │  SignalR   │  │  Background │ │
│  │   (Razor)   │◄─┤    Hub    │◄─┤   Service   │ │
│  └────────────┘  └────────────┘  └──────┬──────┘ │
│                                         │        │
│  ┌────────────────────────────────┐     │        │
│  │     EF Core + SQLite           │◄────┘        │
│  │  (Histórico de Verificações)   │              │
│  └────────────────────────────────┘              │
└──────────────────────────┬───────────────────────┘
                           │ HTTP GET (health checks)
              ┌────────────┼────────────┐
              ▼            ▼            ▼
         ┌────────┐  ┌─────────┐  ┌────────┐
         │ViaCEP  │  │BrasilAPI│  │  IBGE  │  ...
         └────────┘  └─────────┘  └────────┘
```

---

## 🚀 Conceitos PaaS Demonstrados

| Conceito | Implementação |
|----------|---------------|
| **Background Services** | `HealthCheckService` — `IHostedService` que executa verificações periódicas |
| **Real-Time (WebSocket)** | SignalR Hub pushando atualizações para todos os clientes conectados |
| **Server-Side Rendering** | Blazor Server com interatividade no servidor (sem WASM) |
| **ORM + Migrations** | Entity Framework Core com SQLite (EnsureCreated + Seed Data) |
| **Health Monitoring** | Padrão de monitoramento de saúde com métricas (latência, uptime, status) |
| **Dependency Injection** | Todos os serviços registrados via DI nativo do ASP.NET Core |
| **HttpClientFactory** | Pool de conexões HTTP gerenciado pelo framework |

---

## 🛠️ Stack Tecnológica

- **.NET 10** — Runtime e framework
- **Blazor Server** — UI interativa com SignalR nativo
- **SignalR** — Comunicação real-time bidirecional
- **Entity Framework Core** — ORM com SQLite
- **Bootstrap 5** — CSS framework (tema dark customizado)
- **xUnit** — Testes unitários

---

## ⚙️ Como Executar

```bash
# Clonar o repositório
git clone https://github.com/masilvaarcs/service-health-dashboard.git
cd service-health-dashboard

# Executar a aplicação
cd src/ServiceHealth.App
dotnet run

# Acessar no navegador
# https://localhost:5001
```

O banco SQLite é criado automaticamente com seed data na primeira execução.

---

## 📊 Funcionalidades do Dashboard

- **Cards de resumo** — Total de APIs, online, degradadas, offline
- **Filtro por categoria** — CEP, CNPJ, IBGE, Bancos, Feriados, Telefonia, Câmbio
- **Métricas por API** — Latência atual, uptime 24h, latência média
- **Sparkline visual** — Mini gráfico de barras com histórico de latência
- **Indicadores de cor** — Verde (online), amarelo (degradado >2s), vermelho (offline)
- **Atualização automática** — Dados refreshados via SignalR sem reload da página

---

## 📁 Estrutura do Projeto

```
service-health-dashboard/
├── src/
│   └── ServiceHealth.App/
│       ├── Components/
│       │   ├── Layout/           # MainLayout (sem sidebar)
│       │   └── Pages/
│       │       └── Home.razor    # Dashboard principal
│       ├── Data/
│       │   └── HealthDbContext.cs # EF Core + Seed de 10 APIs
│       ├── Hubs/
│       │   └── HealthHub.cs      # SignalR Hub
│       ├── Models/
│       │   ├── ApiMonitorada.cs
│       │   ├── ApiStatusDto.cs
│       │   └── VerificacaoResultado.cs
│       ├── Services/
│       │   └── HealthCheckService.cs  # Background worker
│       └── Program.cs
├── tests/
│   └── ServiceHealth.Tests/
├── ServiceHealth.slnx
└── README.md
```

---

## 🧪 Testes Unitários

| Métrica | Resultado |
|---------|----------|
| **Framework** | xUnit 2.9.3 |
| **Total de Testes** | 18 |
| **Aprovados** | 18 ✅ |
| **Reprovados** | 0 |
| **Classes de Teste** | 4 |
| **Cobertura** | Modelos, DTOs, DbContext |

**Classes testadas:**
- `ApiMonitoradaTests` — Defaults, propriedades, histórico de verificações
- `VerificacaoResultadoTests` — Status online/offline, tempo de resposta
- `ApiStatusDtoTests` — DTOs com uptime e sparkline points
- `HealthDbContextTests` — Seed 10 APIs brasileiras, cascade delete, categorias

```bash
dotnet test --verbosity normal
# Test summary: total: 18; failed: 0; succeeded: 18; skipped: 0
```

---

## 📸 Evidências de Execução

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/evidencia-card.svg">
  <source media="(prefers-color-scheme: light)" srcset="docs/evidencia-card.svg">
  <img alt="Cartão de Evidências — BrApiMonitor" src="docs/evidencia-card.svg" width="100%">
</picture>

</div>

<details>
<summary><strong>📋 Detalhes do ciclo de verificação</strong></summary>

| # | API | Categoria | Status | Latência |
|---|-----|-----------|--------|----------|
| 1 | ViaCEP | 📍 CEP | ✅ 200 | — |
| 2 | BrasilAPI CEP | 📍 CEP | ✅ 200 | — |
| 3 | BrasilAPI CNPJ | 🏢 CNPJ | ✅ 200 | — |
| 4 | BrasilAPI Bancos | 🏦 Bancos | ✅ 200 | 202ms |
| 5 | BrasilAPI Feriados | 📅 Feriados | ✅ 200 | — |
| 6 | BrasilAPI DDD 51 | 📞 Telefonia | ✅ 200 | 197ms |
| 7 | IBGE Estados | 🗺️ IBGE | ✅ 200 | — |
| 8 | IBGE Municípios RS | 🗺️ IBGE | ✅ 200 | — |
| 9 | ReceitaWS CNPJ | 🏢 CNPJ | ✅ 200 | — |
| 10 | AwesomeAPI Câmbio | 💱 Câmbio | ✅ 200 | — |

> **Resultado**: 10/10 APIs online · Menor latência: 197ms · **Ambiente**: .NET 10.0.104 · Blazor Server + SignalR · Testado em 05/04/2026

</details>

---

## 👨‍💻 Autor

<div align="center">

**Marcos Silva** — Desenvolvedor Full Stack Sênior

[![Portfolio](https://img.shields.io/badge/Portfolio-masilvaarcs.github.io-0A66C2?style=for-the-badge)](https://masilvaarcs.github.io/portfolio-hub/)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-marcosprogramador-0A66C2?style=for-the-badge&logo=linkedin)](https://www.linkedin.com/in/marcosprogramador/)
[![GitHub](https://img.shields.io/badge/GitHub-masilvaarcs-181717?style=for-the-badge&logo=github)](https://github.com/masilvaarcs)

</div>

## Showcase — Veja o App em Acao

| Recurso | Descricao |
|---|---|
| [**SHOWCASE.html**](docs/SHOWCASE.html) | Showcase interativo com recortes estilizados |
| [**Portfolio LinkedIn (PDF)**](docs/BrApiMonitor_Portfolio_LinkedIn.html) | Versao PDF premium (5 paginas A4 paisagem) |
