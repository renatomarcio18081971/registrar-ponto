namespace RegistrarPonto.Api.Configuration;

/// <summary>
/// Configurações JWT lidas do appsettings.
/// </summary>
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "RegistrarPonto.Api";
    public string Audience { get; set; } = "RegistrarPonto.App";
    public int ExpirationMinutes { get; set; } = 480;
}
