namespace ServiceHealth.App.Models;

/// <summary>
/// DTO para exibição no dashboard com dados calculados.
/// </summary>
public class ApiStatusDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Icone { get; set; } = "🔗";

    /// <summary>Status atual: online, offline, degradado.</summary>
    public string Status { get; set; } = "desconhecido";

    /// <summary>Última latência medida (ms).</summary>
    public long UltimaLatenciaMs { get; set; }

    /// <summary>Latência média das últimas 24h (ms).</summary>
    public double LatenciaMedia24h { get; set; }

    /// <summary>Uptime % das últimas 24h.</summary>
    public double Uptime24h { get; set; }

    /// <summary>Último status HTTP.</summary>
    public int UltimoStatusCode { get; set; }

    /// <summary>Data/hora da última verificação.</summary>
    public DateTime UltimaVerificacao { get; set; }

    /// <summary>Últimas 30 verificações para sparkline.</summary>
    public List<SparklinePoint> Sparkline { get; set; } = [];
}

public class SparklinePoint
{
    public long LatenciaMs { get; set; }
    public bool Online { get; set; }
    public DateTime Hora { get; set; }
}
