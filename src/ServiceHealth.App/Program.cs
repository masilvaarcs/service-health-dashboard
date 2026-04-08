using Microsoft.EntityFrameworkCore;
using ServiceHealth.App.Components;
using ServiceHealth.App.Data;
using ServiceHealth.App.Hubs;
using ServiceHealth.App.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Server com SignalR
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// EF Core + SQLite
builder.Services.AddDbContext<HealthDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                     ?? "Data Source=servicehealth.db"));

// HttpClient para as verificações de saúde
builder.Services.AddHttpClient("HealthCheck", client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.Add("User-Agent", "ServiceHealthDashboard/1.0");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Background service de monitoramento
builder.Services.AddHostedService<HealthCheckService>();

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Criar/migrar banco automaticamente
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HealthDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

// SignalR Hub
app.MapHub<HealthHub>("/health-hub");

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
