using RegistrarPonto.Api.Application.DependencyInjection;
using RegistrarPonto.Api.DependencyInjection;
using RegistrarPonto.Api.Infrastructure.DependencyInjection;
using RegistrarPonto.Api.Middleware;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Iniciando RegistrarPonto.Api");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                path: "logs/api-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                shared: true));

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new RegistrarPonto.Api.Application.Json.DataMarcacaoLocalJsonConverter());
        });
    builder.Services.AddApiSwagger();
    builder.Services.AddApiForwardedHeaders();
    builder.Services.AddApiCors(builder.Configuration);
    builder.Services.AddApiJwtAuthentication(builder.Configuration);
    builder.Services.AddApiAuthorization();
    builder.Services
        .AddApiApplication()
        .AddApiInfrastructure();

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

    builder.Services
        .AddHealthChecks()
        .AddMySql(connectionString, name: "mysql", timeout: TimeSpan.FromSeconds(3));

    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.UseApiForwardedHeaders();
    app.UseCors(CorsServiceExtensions.PolicyName);
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<DomainExceptionMiddleware>();
    app.UseApiSwagger();

    app.MapControllers();
    app.MapHealthChecks("/health");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Aplicação encerrada inesperadamente");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
