using UserAPI.Services;
using UserAPI.Services.Interfaces;
using UserAPI.Repositories;
using UserAPI.Repositories.Interfaces;
using UserAPI.Middleware;
using UserAPI.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using DotNetEnv;
using Serilog;

// Configure Serilog for structured logging to Seq
// Reads SEQ_URL from environment (docker-compose) or defaults to localhost
var seqUrl = Environment.GetEnvironmentVariable("SEQ_URL") ?? "http://localhost:5341";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.Seq(seqUrl)
    .Enrich.WithProperty("Application", "UserAPI")
    .Enrich.FromLogContext()
    .CreateLogger();

// Create builder - environment is determined by:
// 1. Visual Studio: launchSettings.json sets ASPNETCORE_ENVIRONMENT=Development
// 2. Production: ASPNETCORE_ENVIRONMENT environment variable or defaults to Production
// 3. Command line: --environment flag or launchSettings.json profile
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

Console.WriteLine($"========================================");
Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
Console.WriteLine($"Is Development: {builder.Environment.IsDevelopment()}");
Console.WriteLine($"========================================");

// Load environment variables from .env file for sensitive data (DB, RabbitMQ credentials)
// Try multiple paths to find .env file (works from both command line and VS)
var possiblePaths = new[]
{
    Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..")), // Command line
    Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..")), // VS working directory
    Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..")), // Alternative VS path
    Directory.GetCurrentDirectory() // Current directory
};

string? envFilePath = null;

foreach (var path in possiblePaths)
{
    var testPath = Path.Combine(path, ".env");
    if (File.Exists(testPath))
    {
        envFilePath = testPath;
        break;
    }
}

if (string.IsNullOrEmpty(envFilePath))
{
    Console.WriteLine("WARNING: .env file not found - using configuration from appsettings only");
}
else
{
    try
    {
        DotNetEnv.Env.Load(envFilePath);
        Console.WriteLine($"Loaded .env from: {envFilePath}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error loading .env file: {ex.Message}");
    }
}// Add services to the container
builder.Services.AddControllers();

// Add DbContext
builder.Services.AddDbContext<UserDbContext>(options =>
{
    var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
        ?? builder.Configuration.GetConnectionString("DefaultConnection");

    Console.WriteLine($"Database connection string: {(string.IsNullOrEmpty(connectionString) ? "NOT SET" : "SET")}");

    if (string.IsNullOrEmpty(connectionString))
    {
        throw new InvalidOperationException("Database connection string not configured. Please set DB_CONNECTION_STRING environment variable.");
    }

    options.UseSqlServer(connectionString);
});

// Register application services with Dependency Injection
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<TokenService>();

// Configure MassTransit with RabbitMQ
builder.Services.AddMassTransit(x =>
{
    // Set a clean endpoint name for the bus
    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("user-api", false));
    
    // Add consumer for user authentication requests
    x.AddConsumer<UserAuthenticationRequestConsumer>();
    
    // Configure RabbitMQ
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitHost = Environment.GetEnvironmentVariable("RABBITMQ_HOST");
        var rabbitUser = Environment.GetEnvironmentVariable("RABBITMQ_USER");
        var rabbitPass = Environment.GetEnvironmentVariable("RABBITMQ_PASS");
        
        Console.WriteLine($"RabbitMQ Config - Host: {rabbitHost}, User: {rabbitUser}, Pass: {(string.IsNullOrEmpty(rabbitPass) ? "NOT SET" : "SET")}");
        
        if (string.IsNullOrEmpty(rabbitHost))
        {
            Console.WriteLine("ERROR: RABBITMQ_HOST not configured. Please check .env file loading.");
            throw new InvalidOperationException("RABBITMQ_HOST not configured");
        }
        if (string.IsNullOrEmpty(rabbitUser))
        {
            Console.WriteLine("ERROR: RABBITMQ_USER not configured. Please check .env file loading.");
            throw new InvalidOperationException("RABBITMQ_USER not configured");
        }
        if (string.IsNullOrEmpty(rabbitPass))
        {
            Console.WriteLine("ERROR: RABBITMQ_PASS not configured. Please check .env file loading.");
            throw new InvalidOperationException("RABBITMQ_PASS not configured");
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
        cfg.UseMessageRetry(r => r.Intervals(100, 500, 1000));
        cfg.UseInMemoryOutbox(); // Ensures exactly-once delivery
        
        // Configure receive endpoint for authentication requests
        cfg.ReceiveEndpoint("user-authentication-queue", e =>
        {
            Console.WriteLine("[DEBUG-USERAPI] Configuring receive endpoint: user-authentication-queue");
            e.ConfigureConsumer<UserAuthenticationRequestConsumer>(context);
            Console.WriteLine("[DEBUG-USERAPI] UserAuthenticationRequestConsumer configured on user-authentication-queue");
        });
    });
});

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
        Title = "User Management API",
        Description = "An ASP.NET Core Web API for user management and authentication",
        Contact = new OpenApiContact
        {
            Name = "User API Team",
            Email = "support@user-api.com"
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
    // var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    // var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    // if (File.Exists(xmlPath))
    // {
    //     options.IncludeXmlComments(xmlPath);
    // }

    // Configure servers for Swagger from appsettings
    var swaggerConfig = builder.Configuration.GetSection("Swagger");
    var servers = swaggerConfig.GetSection("Servers").Get<List<SwaggerServer>>();
    if (servers != null)
    {
        foreach (var server in servers)
        {
            options.AddServer(new Microsoft.OpenApi.Models.OpenApiServer 
            { 
                Url = server.Url,
                Description = server.Description
            });
        }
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
Console.WriteLine($"UserAPI Environment: {app.Environment.EnvironmentName}");
Console.WriteLine($"IsDevelopment: {app.Environment.IsDevelopment()}");

if (app.Environment.IsDevelopment())
{
    Console.WriteLine("Enabling Swagger for Development environment");
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // Configure Swagger UI endpoints dynamically from appsettings
        var swaggerConfig = app.Configuration.GetSection("Swagger");
        var servers = swaggerConfig.GetSection("Servers").Get<List<SwaggerServer>>();
        if (servers != null)
        {
            foreach (var server in servers)
            {
                // Use relative path for Swagger endpoint - Swagger UI will prepend current host
                options.SwaggerEndpoint("/swagger/v1/swagger.json", server.Description);
            }
        }
        options.RoutePrefix = "swagger"; // Serve at /swagger path
    });
}
else
{
    Console.WriteLine("WARNING: Swagger NOT enabled - not in Development environment");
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

// Define Swagger server configuration class
public class SwaggerServer
{
    public string Url { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}