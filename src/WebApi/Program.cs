using System.Data;
using System.Text.Json;
using Listably.Application.Common.Behaviors;
using MassTransit;
using Listably.Application.Common.Interfaces;
using Listably.Application.Features.Listings.Import;
using Listably.Infrastructure.AiServices;
using Listably.Infrastructure.Caching;
using Listably.Infrastructure.Messaging;
using Listably.WebApi.Middleware;
using Listably.Infrastructure.Persistence;
using Listably.Infrastructure.Persistence.Repositories;
using Listably.Infrastructure.Storage;
using Listably.WebApi.Endpoints.Cma;
using Listably.WebApi.Endpoints.Compliance;
using Listably.WebApi.Endpoints.Descriptions;
using Listably.WebApi.Endpoints.Listings;
using Listably.WebApi.Endpoints.Marketing;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System.Net.Http", LogEventLevel.Warning)
    .MinimumLevel.Override("MassTransit", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .WriteTo.File(
        new RenderedCompactJsonFormatter(),
        Path.Combine("logs", "listably-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 90,
        fileSizeLimitBytes: 100L * 1024 * 1024)
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(evt =>
            evt.Properties.TryGetValue("OperationType", out var op) &&
            op is ScalarValue sv && sv.Value?.ToString() == "CREATE")
        .WriteTo.File(
            new RenderedCompactJsonFormatter(),
            Path.Combine("logs", "crud", "create-listably-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 90,
            fileSizeLimitBytes: 50L * 1024 * 1024))
    .CreateLogger();

builder.Host.UseSerilog();

// MediatR with all pipeline behaviors
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<ImportListingHandler>();
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AiGuardrailBehavior<,>));
});

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection") ??
        "Host=localhost;Database=listably;Username=listably;Password=listably"));

// Redis distributed cache
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
});

// Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AgentOnly", policy =>
        policy.RequireRole("Agent"));
    options.AddPolicy("MarketingOnly", policy =>
        policy.RequireRole("MarketingLead"));
    options.AddPolicy("AgentOrMarketing", policy =>
        policy.RequireRole("Agent", "MarketingLead"));
    options.AddPolicy("Coordinator", policy =>
        policy.RequireRole("Coordinator"));
    options.AddPolicy("AllRoles", policy =>
        policy.RequireRole("Agent", "MarketingLead", "Coordinator"));
});

// Application services
builder.Services.AddScoped<IListingRepository, ListingRepository>();
builder.Services.AddScoped<IBrandTemplateRepository, BrandTemplateRepository>();
builder.Services.AddScoped<IStorageService, LocalStorageService>();
builder.Services.AddScoped<ICacheService, RedisCacheService>();

var aiConfig = builder.Configuration.GetSection("AiServices");
var useStubs = aiConfig.GetValue<bool>("UseStubs");
var baseUrl = aiConfig.GetValue<string>("BaseUrl") ?? "http://localhost:8000";
var timeout = TimeSpan.FromSeconds(aiConfig.GetValue<int>("TimeoutSeconds", 30));

if (useStubs)
{
    Log.Information("Using AI service stubs (UseStubs=true)");
    builder.Services.AddScoped<IContentGenerationService, ContentGenerationServiceStub>();
    builder.Services.AddScoped<IFairHousingService, FairHousingServiceStub>();
    builder.Services.AddScoped<ICmaService, CmaServiceStub>();
    builder.Services.AddScoped<IMarketingService, MarketingServiceStub>();
}
else
{
    Log.Information("Using AI service HTTP clients (UseStubs=false, BaseUrl={BaseUrl})", baseUrl);

    builder.Services.AddHttpClient<IContentGenerationService, ContentGenerationService>(c =>
    {
        c.BaseAddress = new Uri(aiConfig.GetValue<string>("GenerationUrl") ?? baseUrl);
        c.Timeout = timeout;
    });

    builder.Services.AddHttpClient<IFairHousingService, FairHousingService>(c =>
    {
        c.BaseAddress = new Uri(aiConfig.GetValue<string>("ComplianceUrl") ?? baseUrl);
        c.Timeout = timeout;
    });

    builder.Services.AddHttpClient<ICmaService, CmaService>(c =>
    {
        c.BaseAddress = new Uri(aiConfig.GetValue<string>("CmaUrl") ?? baseUrl);
        c.Timeout = timeout;
    });

    builder.Services.AddHttpClient<IMarketingService, MarketingService>(c =>
    {
        c.BaseAddress = new Uri(aiConfig.GetValue<string>("MarketingUrl") ?? baseUrl);
        c.Timeout = timeout;
    });
}

// Message bus: MassTransit with in-memory transport + outbox
builder.Services.AddMassTransit(cfg =>
{
    cfg.AddEntityFrameworkOutbox<AppDbContext>(o =>
    {
        o.UsePostgres();
        o.QueryDelay = TimeSpan.FromSeconds(1);
        o.IsolationLevel = IsolationLevel.ReadCommitted;
    });

    cfg.UsingInMemory((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });
});
builder.Services.AddScoped<IMessageBus, MessageBus>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Allow JSON serialization of string enums
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

// Middleware pipeline (order matters)
app.UseCors();
app.UseMiddleware<RateLimitingMiddleware>();
app.UseMiddleware<ProblemDetailsMiddleware>();
app.UseMiddleware<AuthMiddleware>();

app.UseSerilogRequestLogging();

// Auto-run migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try { db.Database.Migrate(); }
    catch (Exception ex) { Log.Warning("Database migration skipped: {Error}", ex.Message); }
}

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health");

ListingsEndpoints.Map(app);
DescriptionsEndpoints.Map(app);
ComplianceEndpoints.Map(app);
CmaEndpoints.Map(app);
MarketingEndpoints.Map(app);

app.Run();
