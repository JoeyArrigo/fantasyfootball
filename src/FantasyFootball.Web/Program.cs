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
    // Return 401 for API requests instead of redirecting
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = 401;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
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

// Serve Angular app from wwwroot/browser
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(app.Environment.WebRootPath, "browser")),
    RequestPath = ""
});

// Also serve from wwwroot root for backward compatibility (css, js, etc.)
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();
app.MapHub<FantasyFootball.Web.Hubs.DraftHub>("/drafthub");
app.MapHub<FantasyFootball.Web.Hubs.ScoreboardHub>("/scoreboardhub");

// Fallback to Angular SPA for client-side routing
app.MapFallbackToFile("browser/index.html");

app.Run();
