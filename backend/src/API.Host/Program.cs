using ExhibitionPlatform.API.Host.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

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

    // Rate limiting — in-memory, no Redis
    builder.Services.AddRateLimiter(opts =>
    {
        opts.AddSlidingWindowLimiter("public-exhibitions", o =>
        {
            o.PermitLimit = 300;
            o.Window = TimeSpan.FromMinutes(1);
            o.SegmentsPerWindow = 6;
        });
        opts.AddSlidingWindowLimiter("graphql-search", o =>
        {
            o.PermitLimit = 60;
            o.Window = TimeSpan.FromMinutes(1);
            o.SegmentsPerWindow = 6;
        });
        opts.AddSlidingWindowLimiter("admin-api", o =>
        {
            o.PermitLimit = 120;
            o.Window = TimeSpan.FromMinutes(1);
            o.SegmentsPerWindow = 6;
        });
        opts.AddSlidingWindowLimiter("media-upload", o =>
        {
            o.PermitLimit = 20;
            o.Window = TimeSpan.FromMinutes(1);
            o.SegmentsPerWindow = 6;
        });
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

    // Controllers
    builder.Services.AddControllers();

    // OpenAPI
    builder.Services.AddOpenApi();

    // Health checks (DbContext check added in Task 5 when module is wired)
    builder.Services.AddHealthChecks();

    var app = builder.Build();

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
