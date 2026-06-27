namespace RegistrarPonto.Api.Configuration;

/// <summary>
/// Configuração de CORS lida do appsettings.
/// </summary>
public sealed class CorsSettings
{
    public const string SectionName = "Cors";

    public string[] AllowedOrigins { get; init; } = [];
    public bool AllowAnyOrigin { get; init; }
}
