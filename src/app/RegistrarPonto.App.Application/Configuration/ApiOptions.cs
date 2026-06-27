namespace RegistrarPonto.Application.Configuration;

/// <summary>
/// Configurações de conexão com a API Registrar Ponto.
/// </summary>
public sealed class ApiOptions
{
    public const string SectionName = "Api";

    public string BaseUrl { get; set; } = "http://192.168.18.70:9080";
}
