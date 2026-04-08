using Microsoft.EntityFrameworkCore;
using ServiceHealth.App.Data;
using ServiceHealth.App.Models;

namespace ServiceHealth.Tests;

// ==========================================
// TESTES DE MODELO — ApiMonitorada
// ==========================================

public class ApiMonitoradaTests
{
    [Fact]
    public void ApiMonitorada_Novo_DeveInicializarComPadroes()
    {
        var api = new ApiMonitorada();

        Assert.Equal("GET", api.Metodo);
        Assert.True(api.Ativo);
        Assert.Equal(60, api.IntervaloSegundos);
        Assert.Equal("🔗", api.Icone);
        Assert.Empty(api.Historico);
    }

    [Fact]
    public void ApiMonitorada_DeveArmazenarPropriedades()
    {
        var api = new ApiMonitorada
        {
            Id = 1,
            Nome = "ViaCEP",
            Url = "https://viacep.com.br/ws/01001000/json/",
            Metodo = "GET",
            Categoria = "CEP",
            Descricao = "Consulta CEP",
            Icone = "📍",
            IntervaloSegundos = 120
        };

        Assert.Equal("ViaCEP", api.Nome);
        Assert.Equal("CEP", api.Categoria);
        Assert.Equal(120, api.IntervaloSegundos);
    }

    [Fact]
    public void ApiMonitorada_DevePermitirHistorico()
    {
        var api = new ApiMonitorada { Nome = "Test" };
        api.Historico.Add(new VerificacaoResultado { StatusCode = 200, Online = true, LatenciaMs = 150 });
        api.Historico.Add(new VerificacaoResultado { StatusCode = 500, Online = false, LatenciaMs = 0 });

        Assert.Equal(2, api.Historico.Count);
        Assert.True(api.Historico[0].Online);
        Assert.False(api.Historico[1].Online);
    }
}

// ==========================================
// TESTES DE MODELO — VerificacaoResultado
// ==========================================

public class VerificacaoResultadoTests
{
    [Fact]
    public void VerificacaoResultado_DeveInicializarComPadroes()
    {
        var resultado = new VerificacaoResultado();

        Assert.Equal(0, resultado.StatusCode);
        Assert.False(resultado.Online);
        Assert.Empty(resultado.MensagemErro);
    }

    [Fact]
    public void VerificacaoResultado_Online_DeveRegistrarLatencia()
    {
        var resultado = new VerificacaoResultado
        {
            StatusCode = 200,
            Online = true,
            LatenciaMs = 245
        };

        Assert.True(resultado.Online);
        Assert.Equal(200, resultado.StatusCode);
        Assert.Equal(245, resultado.LatenciaMs);
    }

    [Fact]
    public void VerificacaoResultado_Offline_DeveRegistrarErro()
    {
        var resultado = new VerificacaoResultado
        {
            StatusCode = 500,
            Online = false,
            MensagemErro = "Internal Server Error"
        };

        Assert.False(resultado.Online);
        Assert.Equal("Internal Server Error", resultado.MensagemErro);
    }
}

// ==========================================
// TESTES DE DTO — ApiStatusDto
// ==========================================

public class ApiStatusDtoTests
{
    [Fact]
    public void ApiStatusDto_DeveInicializarComPadroes()
    {
        var dto = new ApiStatusDto();

        Assert.Equal("desconhecido", dto.Status);
        Assert.Equal("🔗", dto.Icone);
        Assert.Empty(dto.Sparkline);
    }

    [Fact]
    public void ApiStatusDto_DeveCalcularUptime()
    {
        var dto = new ApiStatusDto
        {
            Nome = "ViaCEP",
            Status = "online",
            Uptime24h = 99.5,
            LatenciaMedia24h = 180.5,
            UltimaLatenciaMs = 150
        };

        Assert.Equal(99.5, dto.Uptime24h);
        Assert.Equal(180.5, dto.LatenciaMedia24h);
    }

    [Fact]
    public void SparklinePoint_DeveRegistrarDados()
    {
        var point = new SparklinePoint
        {
            LatenciaMs = 250,
            Online = true,
            Hora = DateTime.UtcNow
        };

        Assert.True(point.Online);
        Assert.Equal(250, point.LatenciaMs);
    }

    [Fact]
    public void ApiStatusDto_DeveConterSparkline()
    {
        var dto = new ApiStatusDto { Nome = "Test" };
        for (int i = 0; i < 30; i++)
        {
            dto.Sparkline.Add(new SparklinePoint
            {
                LatenciaMs = 100 + i * 10,
                Online = true,
                Hora = DateTime.UtcNow.AddMinutes(-30 + i)
            });
        }

        Assert.Equal(30, dto.Sparkline.Count);
    }
}

// ==========================================
// TESTES DE BANCO — HealthDbContext com SQLite InMemory
// ==========================================

public class HealthDbContextTests : IDisposable
{
    private readonly HealthDbContext _db;

    public HealthDbContextTests()
    {
        var options = new DbContextOptionsBuilder<HealthDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _db = new HealthDbContext(options);
        _db.Database.OpenConnection();
        _db.Database.EnsureCreated();
    }

    [Fact]
    public void SeedData_DeveCriar10Apis()
    {
        var apis = _db.ApisMonitoradas.ToList();

        Assert.Equal(10, apis.Count);
    }

    [Fact]
    public void SeedData_DeveConterViaCEP()
    {
        var api = _db.ApisMonitoradas.FirstOrDefault(a => a.Nome == "ViaCEP");

        Assert.NotNull(api);
        Assert.Contains("viacep.com.br", api.Url);
        Assert.Equal("CEP", api.Categoria);
    }

    [Fact]
    public void SeedData_DeveConterBrasilAPI()
    {
        var api = _db.ApisMonitoradas.FirstOrDefault(a => a.Nome == "BrasilAPI CEP v2");

        Assert.NotNull(api);
        Assert.Contains("brasilapi.com.br", api.Url);
    }

    [Fact]
    public void SeedData_DeveConterIBGE()
    {
        var apis = _db.ApisMonitoradas.Where(a => a.Categoria == "IBGE").ToList();

        Assert.True(apis.Count >= 2);
    }

    [Fact]
    public void SeedData_TodasApisDevemEstarAtivas()
    {
        var inativas = _db.ApisMonitoradas.Where(a => !a.Ativo).Count();

        Assert.Equal(0, inativas);
    }

    [Fact]
    public async Task Verificacao_DeveAssociarComApi()
    {
        var api = await _db.ApisMonitoradas.FirstAsync();
        var verificacao = new VerificacaoResultado
        {
            StatusCode = 200,
            Online = true,
            LatenciaMs = 150,
            ApiMonitoradaId = api.Id
        };

        _db.Verificacoes.Add(verificacao);
        await _db.SaveChangesAsync();

        var salva = await _db.Verificacoes.FirstOrDefaultAsync(v => v.ApiMonitoradaId == api.Id);
        Assert.NotNull(salva);
        Assert.Equal(200, salva.StatusCode);
    }

    [Fact]
    public async Task CascadeDelete_DeveRemoverVerificacoesComApi()
    {
        var api = await _db.ApisMonitoradas.FirstAsync();
        _db.Verificacoes.Add(new VerificacaoResultado
        {
            StatusCode = 200, Online = true, LatenciaMs = 100, ApiMonitoradaId = api.Id
        });
        await _db.SaveChangesAsync();

        _db.ApisMonitoradas.Remove(api);
        await _db.SaveChangesAsync();

        Assert.Empty(_db.Verificacoes.Where(v => v.ApiMonitoradaId == api.Id));
    }

    [Fact]
    public void SeedData_DeveConterCategoriasVariadas()
    {
        var categorias = _db.ApisMonitoradas.Select(a => a.Categoria).Distinct().ToList();

        Assert.True(categorias.Count >= 4);
        Assert.Contains("CEP", categorias);
        Assert.Contains("CNPJ", categorias);
        Assert.Contains("IBGE", categorias);
    }

    public void Dispose() => _db.Dispose();
}
