using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ServiceHealth.App.Data;
using ServiceHealth.App.Models;
using ServiceHealth.App.Services;

namespace ServiceHealth.App.Hubs;

/// <summary>
/// SignalR Hub para comunicação real-time do dashboard.
/// Clientes recebem atualizações automáticas via "AtualizarDashboard".
/// </summary>
public class HealthHub : Hub
{
    private readonly IServiceScopeFactory _scopeFactory;

    public HealthHub(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// Chamado quando um cliente se conecta — envia o status atual imediatamente.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HealthDbContext>();

        var statusList = await HealthCheckService.MontarStatusListAsync(db, Context.ConnectionAborted);
        await Clients.Caller.SendAsync("AtualizarDashboard", statusList);

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Cliente solicita dados de histórico de uma API específica (últimas 100 verificações).
    /// </summary>
    public async Task SolicitarHistorico(int apiId)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HealthDbContext>();

        var historico = await db.Verificacoes
            .Where(v => v.ApiMonitoradaId == apiId)
            .OrderByDescending(v => v.VerificadoEm)
            .Take(100)
            .OrderBy(v => v.VerificadoEm)
            .Select(v => new SparklinePoint
            {
                LatenciaMs = v.LatenciaMs,
                Online = v.Online,
                Hora = v.VerificadoEm
            })
            .ToListAsync(Context.ConnectionAborted);

        await Clients.Caller.SendAsync("HistoricoRecebido", apiId, historico);
    }
}
