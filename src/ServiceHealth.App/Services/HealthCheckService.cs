using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ServiceHealth.App.Data;
using ServiceHealth.App.Hubs;
using ServiceHealth.App.Models;
using System.Diagnostics;

namespace ServiceHealth.App.Services;

/// <summary>
/// Serviço em background que monitora a saúde das APIs cadastradas.
/// Executa verificações periódicas e notifica clientes via SignalR.
/// </summary>
public sealed class HealthCheckService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHubContext<HealthHub> _hub;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<HealthCheckService> _logger;

    // Controle de intervalos por API
    private readonly Dictionary<int, DateTime> _proximaVerificacao = new();

    public HealthCheckService(
        IServiceScopeFactory scopeFactory,
        IHubContext<HealthHub> hub,
        IHttpClientFactory httpClientFactory,
        ILogger<HealthCheckService> logger)
    {
        _scopeFactory = scopeFactory;
        _hub = hub;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("HealthCheckService iniciado.");

        // Aguarda 3 segundos para o app inicializar
        await Task.Delay(3000, stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ExecutarCicloAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no ciclo de verificação.");
            }

            // Tick do loop principal: 5 segundos
            await Task.Delay(5000, stoppingToken);
        }

        _logger.LogInformation("HealthCheckService finalizado.");
    }

    private async Task ExecutarCicloAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HealthDbContext>();

        var apis = await db.ApisMonitoradas
            .Where(a => a.Ativo)
            .ToListAsync(ct);

        var agora = DateTime.UtcNow;
        var tarefas = new List<Task>();

        foreach (var api in apis)
        {
            // Verificar se já é hora de checar esta API
            if (_proximaVerificacao.TryGetValue(api.Id, out var proxima) && agora < proxima)
                continue;

            _proximaVerificacao[api.Id] = agora.AddSeconds(api.IntervaloSegundos);
            tarefas.Add(VerificarApiAsync(db, api, ct));
        }

        if (tarefas.Count > 0)
        {
            await Task.WhenAll(tarefas);
            await db.SaveChangesAsync(ct);

            // Notificar todos os clientes conectados
            var statusList = await MontarStatusListAsync(db, ct);
            await _hub.Clients.All.SendAsync("AtualizarDashboard", statusList, ct);
        }
    }

    private async Task VerificarApiAsync(HealthDbContext db, ApiMonitorada api, CancellationToken ct)
    {
        var resultado = new VerificacaoResultado
        {
            ApiMonitoradaId = api.Id,
            VerificadoEm = DateTime.UtcNow
        };

        var client = _httpClientFactory.CreateClient("HealthCheck");
        var sw = Stopwatch.StartNew();

        try
        {
            using var request = new HttpRequestMessage(new HttpMethod(api.Metodo), api.Url);
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);

            sw.Stop();

            resultado.StatusCode = (int)response.StatusCode;
            resultado.LatenciaMs = sw.ElapsedMilliseconds;
            resultado.Online = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode)
                resultado.MensagemErro = $"HTTP {resultado.StatusCode}: {response.ReasonPhrase}";
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            sw.Stop();
            resultado.StatusCode = 0;
            resultado.LatenciaMs = sw.ElapsedMilliseconds;
            resultado.Online = false;
            resultado.MensagemErro = "Timeout — a API não respondeu a tempo.";
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            resultado.StatusCode = 0;
            resultado.LatenciaMs = sw.ElapsedMilliseconds;
            resultado.Online = false;
            resultado.MensagemErro = $"Erro de conexão: {ex.Message}";
        }

        _logger.LogInformation(
            "{Api} → {Status} em {Ms}ms",
            api.Nome, resultado.Online ? "✅" : "❌", resultado.LatenciaMs);

        db.Verificacoes.Add(resultado);
    }

    /// <summary>
    /// Monta a lista de status para o dashboard a partir das últimas verificações.
    /// </summary>
    public static async Task<List<ApiStatusDto>> MontarStatusListAsync(HealthDbContext db, CancellationToken ct)
    {
        var apis = await db.ApisMonitoradas
            .Where(a => a.Ativo)
            .ToListAsync(ct);

        var limite24h = DateTime.UtcNow.AddHours(-24);
        var resultado = new List<ApiStatusDto>();

        foreach (var api in apis)
        {
            var verificacoes24h = await db.Verificacoes
                .Where(v => v.ApiMonitoradaId == api.Id && v.VerificadoEm >= limite24h)
                .OrderByDescending(v => v.VerificadoEm)
                .ToListAsync(ct);

            var ultima = verificacoes24h.FirstOrDefault();

            var dto = new ApiStatusDto
            {
                Id = api.Id,
                Nome = api.Nome,
                Url = api.Url,
                Categoria = api.Categoria,
                Descricao = api.Descricao,
                Icone = api.Icone,
                UltimoStatusCode = ultima?.StatusCode ?? 0,
                UltimaLatenciaMs = ultima?.LatenciaMs ?? 0,
                UltimaVerificacao = ultima?.VerificadoEm ?? DateTime.MinValue,
                LatenciaMedia24h = verificacoes24h.Count > 0 ? verificacoes24h.Average(v => v.LatenciaMs) : 0,
                Uptime24h = verificacoes24h.Count > 0
                    ? Math.Round(verificacoes24h.Count(v => v.Online) * 100.0 / verificacoes24h.Count, 1)
                    : 0,
                Status = ultima switch
                {
                    null => "desconhecido",
                    { Online: true, LatenciaMs: > 2000 } => "degradado",
                    { Online: true } => "online",
                    _ => "offline"
                },
                Sparkline = verificacoes24h
                    .Take(30)
                    .OrderBy(v => v.VerificadoEm)
                    .Select(v => new SparklinePoint
                    {
                        LatenciaMs = v.LatenciaMs,
                        Online = v.Online,
                        Hora = v.VerificadoEm
                    })
                    .ToList()
            };

            resultado.Add(dto);
        }

        return resultado.OrderBy(r => r.Categoria).ThenBy(r => r.Nome).ToList();
    }
}
