using Microsoft.EntityFrameworkCore;
using ServiceHealth.App.Models;

namespace ServiceHealth.App.Data;

public class HealthDbContext : DbContext
{
    public HealthDbContext(DbContextOptions<HealthDbContext> options) : base(options) { }

    public DbSet<ApiMonitorada> ApisMonitoradas => Set<ApiMonitorada>();
    public DbSet<VerificacaoResultado> Verificacoes => Set<VerificacaoResultado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApiMonitorada>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Url).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Metodo).HasMaxLength(10);
            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.Descricao).HasMaxLength(300);
            entity.Property(e => e.Icone).HasMaxLength(10);

            entity.HasMany(e => e.Historico)
                  .WithOne()
                  .HasForeignKey(v => v.ApiMonitoradaId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VerificacaoResultado>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MensagemErro).HasMaxLength(500);
            entity.HasIndex(e => e.VerificadoEm);
            entity.HasIndex(e => e.ApiMonitoradaId);
        });

        SeedApis(modelBuilder);
    }

    private static void SeedApis(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApiMonitorada>().HasData(
            // --- CEP ---
            new ApiMonitorada
            {
                Id = 1,
                Nome = "ViaCEP",
                Url = "https://viacep.com.br/ws/01001000/json/",
                Metodo = "GET",
                Categoria = "CEP",
                Descricao = "Consulta de endereços por CEP — gratuita e sem autenticação.",
                Icone = "📍",
                IntervaloSegundos = 60
            },
            new ApiMonitorada
            {
                Id = 2,
                Nome = "BrasilAPI CEP v2",
                Url = "https://brasilapi.com.br/api/cep/v2/01001000",
                Metodo = "GET",
                Categoria = "CEP",
                Descricao = "CEP com dados extra (coordenadas, tipo de logradouro).",
                Icone = "📍",
                IntervaloSegundos = 60
            },

            // --- CNPJ ---
            new ApiMonitorada
            {
                Id = 3,
                Nome = "BrasilAPI CNPJ",
                Url = "https://brasilapi.com.br/api/cnpj/v1/00000000000191",
                Metodo = "GET",
                Categoria = "CNPJ",
                Descricao = "Consulta dados de empresas pela Receita Federal (CNPJ do Banco do Brasil).",
                Icone = "🏢",
                IntervaloSegundos = 120
            },
            new ApiMonitorada
            {
                Id = 4,
                Nome = "ReceitaWS CNPJ",
                Url = "https://receitaws.com.br/v1/cnpj/00000000000191",
                Metodo = "GET",
                Categoria = "CNPJ",
                Descricao = "Consulta CNPJ com limite de 3 requisições/minuto no free tier.",
                Icone = "🏢",
                IntervaloSegundos = 180
            },

            // --- IBGE ---
            new ApiMonitorada
            {
                Id = 5,
                Nome = "IBGE Localidades — Estados",
                Url = "https://servicodados.ibge.gov.br/api/v1/localidades/estados",
                Metodo = "GET",
                Categoria = "IBGE",
                Descricao = "Lista os 27 estados brasileiros.",
                Icone = "🗺️",
                IntervaloSegundos = 90
            },
            new ApiMonitorada
            {
                Id = 6,
                Nome = "IBGE Localidades — Municípios RS",
                Url = "https://servicodados.ibge.gov.br/api/v1/localidades/estados/43/municipios",
                Metodo = "GET",
                Categoria = "IBGE",
                Descricao = "Lista municípios do Rio Grande do Sul.",
                Icone = "🗺️",
                IntervaloSegundos = 90
            },

            // --- Bancos ---
            new ApiMonitorada
            {
                Id = 7,
                Nome = "BrasilAPI Bancos",
                Url = "https://brasilapi.com.br/api/banks/v1",
                Metodo = "GET",
                Categoria = "Bancos",
                Descricao = "Lista de todos os bancos registrados no Brasil.",
                Icone = "🏦",
                IntervaloSegundos = 120
            },

            // --- Feriados ---
            new ApiMonitorada
            {
                Id = 8,
                Nome = $"BrasilAPI Feriados {DateTime.Now.Year}",
                Url = $"https://brasilapi.com.br/api/feriados/v1/{DateTime.Now.Year}",
                Metodo = "GET",
                Categoria = "Feriados",
                Descricao = $"Feriados nacionais brasileiros de {DateTime.Now.Year}.",
                Icone = "📅",
                IntervaloSegundos = 300
            },

            // --- DDD ---
            new ApiMonitorada
            {
                Id = 9,
                Nome = "BrasilAPI DDD 51",
                Url = "https://brasilapi.com.br/api/ddd/v1/51",
                Metodo = "GET",
                Categoria = "Telefonia",
                Descricao = "Cidades atendidas pelo DDD 51 (Porto Alegre e região).",
                Icone = "📞",
                IntervaloSegundos = 120
            },

            // --- Câmbio ---
            new ApiMonitorada
            {
                Id = 10,
                Nome = "AwesomeAPI Câmbio USD-BRL",
                Url = "https://economia.awesomeapi.com.br/last/USD-BRL",
                Metodo = "GET",
                Categoria = "Câmbio",
                Descricao = "Cotação do dólar em tempo real (USD → BRL).",
                Icone = "💱",
                IntervaloSegundos = 60
            }
        );
    }
}
