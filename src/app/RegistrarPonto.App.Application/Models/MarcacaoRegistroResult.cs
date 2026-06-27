using RegistrarPonto.Domain.Entities;

namespace RegistrarPonto.Application.Models;

/// <summary>
/// Resultado do registro de marcação com indicação de sincronização imediata ou pendente.
/// </summary>
public sealed class MarcacaoRegistroResult
{
    public Marcacao Marcacao { get; init; } = null!;

    public bool SincronizadaOnline { get; init; }
}
