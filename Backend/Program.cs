using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Backend.Data;
using Backend.Services;
using Backend.Hubs;
using DotNetEnv;

var envPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".env");
if (File.Exists(envPath))
    Env.Load(envPath);
else
    Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables(prefix: "DB_");

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
     ?? $"Server={builder.Configuration["DB_HOST"]};Port={builder.Configuration["DB_PORT"] ?? ""};Database={builder.Configuration["DB_NAME"] ?? ""};User={builder.Configuration["DB_USER"] ?? ""};Password={builder.Configuration["DB_PASSWORD"] ?? ""};";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

builder.Services.AddScoped<DashboardService>();

builder.Services.AddSignalR();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.UseCors();
app.MapControllers();
app.MapHub<DashboardHub>("/hubs/dashboard");

app.Run();
