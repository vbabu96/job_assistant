using JobAssistantApi.Data;
using JobAssistantApi.Data.Repositories;
using JobAssistantApi.Data.Repositories.Interfaces;
using JobAssistantApi.Services;
using JobAssistantApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

// EF Core with SQLite — database file path comes from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Repositories — AddScoped means one instance per HTTP request (correct for DbContext-backed repos)
builder.Services.AddScoped<IResumeRepository, ResumeRepository>();
builder.Services.AddScoped<IResumeAnalysisRepository, ResumeAnalysisRepository>();

// Services
builder.Services.AddScoped<IResumeService, ResumeService>();
builder.Services.AddSingleton<IDocumentParser, DocumentParserService>();

// Semantic Kernel
var apiKey = builder.Configuration["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException("OpenAI:ApiKey is not configured.");
var modelId = builder.Configuration["OpenAI:ChatModelId"] ?? "gpt-4o-mini";

builder.Services.AddSingleton(sp =>
    Kernel.CreateBuilder()
        .AddOpenAIChatCompletion(modelId, apiKey)
        .Build()
);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

// Auto-apply migrations on startup so the SQLite file and tables are created automatically
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();

app.MapControllers();

app.Run();
