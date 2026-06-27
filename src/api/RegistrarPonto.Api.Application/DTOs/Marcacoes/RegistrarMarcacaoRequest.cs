using RegistrarPonto.Api.Domain.Enums;

namespace RegistrarPonto.Api.Application.DTOs.Marcacoes;

/// <summary>
/// Payload para registro de marcação de ponto.
/// </summary>
public sealed class RegistrarMarcacaoRequest
{
    public Guid Id { get; init; }
    public TipoMarcacao TipoMarcacao { get; init; }
    public DadosMarcacaoDto DadosMarcacao { get; init; } = new();
}
