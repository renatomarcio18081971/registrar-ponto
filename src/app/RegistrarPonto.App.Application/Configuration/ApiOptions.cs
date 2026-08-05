namespace RegistrarPonto.Application.Configuration;

/// <summary>
/// Configurações de conexão com a API Registrar Ponto.
/// </summary>
public sealed class ApiOptions
{
    public const string SectionName = "Api";

    public string BaseUrl { get; set; } = "https://nexustime.cyberconsultoria.com.br";
}
