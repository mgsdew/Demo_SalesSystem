using PaymentAPI.Services;
using PaymentAPI.Services.Interfaces;
using PaymentAPI.Repositories;
using PaymentAPI.Repositories.Interfaces;
using PaymentAPI.Middleware;
using PaymentAPI.Data;
using MassTransit;
using Microsoft.OpenApi.Models;
using System.Reflection;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using PaymentAPI.Models.Messages;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for structured logging to Seq
// Reads SEQ_URL from environment (docker-compose) or defaults to localhost
var seqUrl = Environment.GetEnvironmentVariable("SEQ_URL") ?? "http://localhost:5341";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.Seq(seqUrl)
    .Enrich.WithProperty("Application", "PaymentAPI")
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Load environment variables from .env file
// Robust path resolution for different execution contexts (VS, CLI, Docker)
string GetEnvFilePath()
{
    // Try multiple paths to find .env file (works from both command line and VS)
    var possiblePaths = new[]
    {
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..")), // Command line
        Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..")), // VS working directory
        Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..")), // Alternative VS path
        Directory.GetCurrentDirectory() // Current directory
    };

    foreach (var path in possiblePaths)
    {
        var testPath = Path.Combine(path, ".env");
        if (File.Exists(testPath))
        {
            return testPath;
        }
    }

    return null; // No .env file found
}

var envFilePath = GetEnvFilePath();
if (!string.IsNullOrEmpty(envFilePath))
{
    Env.Load(envFilePath);
}

// Add services to the container
builder.Services.AddControllers();

// Add DbContext
builder.Services.AddDbContext<PaymentDbContext>(options =>
{
    var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
        ?? builder.Configuration.GetConnectionString("DefaultConnection");

    if (string.IsNullOrEmpty(connectionString))
    {
        throw new InvalidOperationException("Database connection string not configured. Please set DB_CONNECTION_STRING environment variable.");
    }

    options.UseSqlServer(connectionString);
});

// Register Redis connection
builder.Services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(sp =>
{
    var redisHost = Environment.GetEnvironmentVariable("REDIS_HOST");
    var redisPort = Environment.GetEnvironmentVariable("REDIS_PORT");
    var redisPassword = Environment.GetEnvironmentVariable("REDIS_PASSWORD");
    
    if (string.IsNullOrEmpty(redisHost))
    {
        throw new InvalidOperationException("REDIS_HOST environment variable not configured");
    }
    if (string.IsNullOrEmpty(redisPort))
    {
        throw new InvalidOperationException("REDIS_PORT environment variable not configured");
    }
    
    var configuration = $"{redisHost}:{redisPort}";
    if (!string.IsNullOrEmpty(redisPassword))
    {
        configuration += $",password={redisPassword}";
    }
    
    return StackExchange.Redis.ConnectionMultiplexer.Connect(configuration);
});

// Register application services with Dependency Injection
builder.Services.AddScoped<ICardPaymentService, CardPaymentService>();
builder.Services.AddScoped<ICardPaymentRepository, CardPaymentRepository>();
builder.Services.AddScoped<IMessagePublisher, MessagePublisher>();
builder.Services.AddScoped<IUserCacheService, UserCacheService>();

// Configure MassTransit with RabbitMQ
builder.Services.AddMassTransit(x =>
{
    // Set a clean endpoint name for the bus
    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("payment-api", false));
    
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitHost = Environment.GetEnvironmentVariable("RABBITMQ_HOST");
        var rabbitUser = Environment.GetEnvironmentVariable("RABBITMQ_USER");
        var rabbitPass = Environment.GetEnvironmentVariable("RABBITMQ_PASS");
        
        if (string.IsNullOrEmpty(rabbitHost))
        {
            throw new InvalidOperationException("RABBITMQ_HOST environment variable not configured");
        }
        if (string.IsNullOrEmpty(rabbitUser))
        {
            throw new InvalidOperationException("RABBITMQ_USER environment variable not configured");
        }
        if (string.IsNullOrEmpty(rabbitPass))
        {
            throw new InvalidOperationException("RABBITMQ_PASS environment variable not configured");
        }
        
        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPass);
        });
        
        // Configure retry policy with exponential backoff
        cfg.UseMessageRetry(r => r.Exponential(5, TimeSpan.FromSeconds(1), TimeSpan.FromMinutes(5), TimeSpan.FromSeconds(2)));

        // Configure circuit breaker
        cfg.UseCircuitBreaker(cb =>
        {
            cb.TrackingPeriod = TimeSpan.FromMinutes(1);
            cb.TripThreshold = 15;
            cb.ActiveThreshold = 10;
            cb.ResetInterval = TimeSpan.FromMinutes(5);
        });

        // Configure rate limiting
        cfg.UseRateLimit(1000, TimeSpan.FromSeconds(1));

        // Configure dead letter queue
        cfg.UseInMemoryOutbox(); // Ensures exactly-once delivery
        
        Console.WriteLine($"[DEBUG-PAYMENTAPI] MassTransit RabbitMQ configured for {rabbitHost}");
        // Note: No ConfigureEndpoints needed for sender-only service
        Console.WriteLine("[DEBUG-PAYMENTAPI] MassTransit configured for request-response communication");
    });
});

Console.WriteLine("[DEBUG-PAYMENTAPI] About to register UserAuthenticationService");
builder.Services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();
Console.WriteLine("[DEBUG-PAYMENTAPI] UserAuthenticationService registered");

// Configure Application Insights for Azure Monitor
var appInsightsConnectionString = Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING");
if (!string.IsNullOrEmpty(appInsightsConnectionString))
{
    builder.Services.AddApplicationInsightsTelemetry(options =>
    {
        options.ConnectionString = appInsightsConnectionString;
        options.EnableAdaptiveSampling = true;
        options.EnableQuickPulseMetricStream = true;
        options.EnableDependencyTrackingTelemetryModule = true;
        options.EnableRequestTrackingTelemetryModule = true;
        options.EnableEventCounterCollectionModule = true;
    });
}

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
if (!string.IsNullOrEmpty(appInsightsConnectionString))
{
    builder.Logging.AddApplicationInsights(
        configureTelemetryConfiguration: (config) => config.ConnectionString = appInsightsConnectionString,
        configureApplicationInsightsLoggerOptions: (options) => { });
}

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Payment Card Validation API",
        Description = "An ASP.NET Core Web API for validating credit card numbers using the Luhn algorithm",
        Contact = new OpenApiContact
        {
            Name = "Payment API Team",
            Email = "mgsdew03@gmail.com"
        }
    });

    // Add Authorization support to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Please enter a valid token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "Token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Enable XML comments for Swagger documentation
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Add CORS policy for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ========================================
// HEALTH CHECKS CONFIGURATION
// ========================================

// Add comprehensive health checks for all infrastructure dependencies
var dbConnectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");
var redisHost = Environment.GetEnvironmentVariable("REDIS_HOST");
var redisPort = Environment.GetEnvironmentVariable("REDIS_PORT");
var redisPassword = Environment.GetEnvironmentVariable("REDIS_PASSWORD");
var redisConnectionString = $"{redisHost}:{redisPort}";
if (!string.IsNullOrEmpty(redisPassword))
{
    redisConnectionString += $",password={redisPassword}";
}

builder.Services.AddHealthChecks()
    // SQL Server Database
    .AddSqlServer(
        connectionString: dbConnectionString!,
        name: "sqlserver",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: new[] { "db", "sql", "sqlserver" },
        timeout: TimeSpan.FromSeconds(5)
    )
    // RabbitMQ Message Broker
    .AddRabbitMQ(
        name: "rabbitmq",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded,
        tags: new[] { "messagebroker", "rabbitmq" },
        timeout: TimeSpan.FromSeconds(3)
    )
    // Redis Cache (Optional - graceful degradation if unavailable)
    .AddRedis(
        redisConnectionString: redisConnectionString,
        name: "redis",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded,
        tags: new[] { "cache", "redis" },
        timeout: TimeSpan.FromSeconds(3)
    );

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Payment API v1");
        //options.RoutePrefix = string.Empty; // Serve Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

// Use custom authentication middleware 
app.UseAuthTokenMiddleware();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();

// Make the Program class accessible for integration tests
public partial class Program { }
