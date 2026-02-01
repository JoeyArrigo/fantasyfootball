using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FantasyFootball.Web.Configuration;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddSignalR();

// Configure EF Core with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Identity
builder.Services.AddIdentity<Team, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/";
    options.AccessDeniedPath = "/";
});

// Register services
builder.Services.AddScoped<DraftService>();
builder.Services.AddScoped<ScoringService>();

// Configure LiveScoring options
builder.Services.Configure<LiveScoringOptions>(options =>
{
    builder.Configuration.GetSection(LiveScoringOptions.SectionName).Bind(options);

    // Allow API key from SPORTRADAR_API_KEY environment variable
    var envApiKey = Environment.GetEnvironmentVariable("SPORTRADAR_API_KEY");
    if (!string.IsNullOrEmpty(envApiKey))
    {
        options.ApiKey = envApiKey;
    }
});

// Register SportsRadar HTTP client
builder.Services.AddHttpClient<SportsRadarClient>();

// Register StatsSyncService
builder.Services.AddScoped<StatsSyncService>();

// Register LiveScoringService as hosted service
builder.Services.AddHostedService<LiveScoringService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();
app.MapHub<FantasyFootball.Web.Hubs.DraftHub>("/drafthub");
app.MapHub<FantasyFootball.Web.Hubs.ScoreboardHub>("/scoreboardhub");

app.Run();
