namespace ServiceHealth.App.Models;

/// <summary>
/// Resultado de uma verificação de saúde de API.
/// </summary>
public class VerificacaoResultado
{
    public int Id { get; set; }

    /// <summary>Status HTTP retornado (200, 404, 500, 0 para timeout).</summary>
    public int StatusCode { get; set; }

    /// <summary>Latência em milissegundos.</summary>
    public long LatenciaMs { get; set; }

    /// <summary>Se a verificação foi bem-sucedida (status 2xx).</summary>
    public bool Online { get; set; }

    /// <summary>Mensagem de erro, se houver.</summary>
    public string MensagemErro { get; set; } = string.Empty;

    /// <summary>Data/hora da verificação.</summary>
    public DateTime VerificadoEm { get; set; } = DateTime.UtcNow;

    // Navegação
    public int ApiMonitoradaId { get; set; }
}
