namespace ServiceHealth.App.Models;

/// <summary>
/// Representa uma API monitorada pelo sistema.
/// </summary>
public class ApiMonitorada
{
    public int Id { get; set; }

    /// <summary>Nome amigável da API (ex: "ViaCEP").</summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>URL do endpoint a ser verificado.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Método HTTP (GET ou POST).</summary>
    public string Metodo { get; set; } = "GET";

    /// <summary>Categoria da API (CEP, CNPJ, IBGE, Outros).</summary>
    public string Categoria { get; set; } = string.Empty;

    /// <summary>Descrição curta do que a API faz.</summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Ícone (emoji).</summary>
    public string Icone { get; set; } = "🔗";

    /// <summary>Se o monitoramento está ativo.</summary>
    public bool Ativo { get; set; } = true;

    /// <summary>Intervalo de verificação em segundos.</summary>
    public int IntervaloSegundos { get; set; } = 60;

    // Navegação
    public List<VerificacaoResultado> Historico { get; set; } = [];
}
