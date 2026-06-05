using ExhibitionPlatform.API.Host.Middleware;
using ExhibitionPlatform.Modules.Exhibitions;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using System.Threading.RateLimiting;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog
    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console());

    // OpenTelemetry
    builder.Services.AddOpenTelemetry()
        .ConfigureResource(r => r.AddService("exhibition-platform"))
        .WithTracing(t => t
            .AddAspNetCoreInstrumentation()
            .AddOtlpExporter())
        .WithMetrics(m => m
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddPrometheusExporter());

    // Rate limiting — per-IP partitioned sliding window (no Redis required at this scale)
    builder.Services.AddRateLimiter(opts =>
    {
        static string IpKey(HttpContext ctx) =>
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        opts.AddPolicy("public-exhibitions", ctx =>
            RateLimitPartition.GetSlidingWindowLimiter(IpKey(ctx), _ =>
                new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 300, Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6, QueueLimit = 0
                }));

        opts.AddPolicy("graphql-search", ctx =>
            RateLimitPartition.GetSlidingWindowLimiter(IpKey(ctx), _ =>
                new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 60, Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6, QueueLimit = 0
                }));

        opts.AddPolicy("admin-api", ctx =>
            RateLimitPartition.GetSlidingWindowLimiter(IpKey(ctx), _ =>
                new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 120, Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6, QueueLimit = 0
                }));

        opts.AddPolicy("media-upload", ctx =>
            RateLimitPartition.GetSlidingWindowLimiter(IpKey(ctx), _ =>
                new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 20, Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6, QueueLimit = 0
                }));
    });

    // CORS
    builder.Services.AddCors(opts => opts.AddDefaultPolicy(p =>
        p.WithOrigins(
            builder.Configuration.GetValue<string>("AllowedOrigins:Web") ?? "http://localhost:3000",
            builder.Configuration.GetValue<string>("AllowedOrigins:Admin") ?? "http://localhost:3000")
         .AllowAnyHeader()
         .AllowAnyMethod()));

    // API versioning
    builder.Services.AddApiVersioning(opts =>
    {
        opts.DefaultApiVersion = new Asp.Versioning.ApiVersion(1);
        opts.AssumeDefaultVersionWhenUnspecified = true;
    });

    // Exhibitions module
    builder.Services.AddExhibitionsModule(builder.Configuration);

    // Controllers
    builder.Services.AddControllers();

    // OpenAPI
    builder.Services.AddOpenApi();

    // Health checks
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<ExhibitionPlatform.Modules.Exhibitions.Infrastructure.Persistence.ExhibitionsDbContext>();

    var app = builder.Build();

    // HTTPS terminated at Nginx; no UseHttpsRedirection inside the container.
    // In prod, Nginx enforces TLS and sends X-Forwarded-Proto. Add HSTS there.
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseSerilogRequestLogging();
    app.UseCors();
    app.UseRateLimiter();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.MapPrometheusScrapingEndpoint("/metrics");
    app.MapHealthChecks("/health/live");
    app.MapHealthChecks("/health/ready");
    app.MapControllers();

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
