namespace RegistrarPonto.Api.Configuration;

/// <summary>
/// Configurações JWT lidas do appsettings.
/// </summary>
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; init; } = string.Empty;
    public string Issuer { get; init; } = "RegistrarPonto.Api";
    public string Audience { get; init; } = "RegistrarPonto.App";
    public int ExpirationMinutes { get; init; } = 480;
}
