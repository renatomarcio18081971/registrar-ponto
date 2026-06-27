namespace RegistrarPonto.Api.Domain.Common;

/// <summary>
/// Identificador base das entidades de domínio da API.
/// O <see cref="Id"/> é gerado no app (GUID) e enviado na sincronização para garantir idempotência.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Chave primária definida pelo app mobile; evita duplicidade em reenvios da mesma operação.
    /// </summary>
    public Guid Id { get; set; }
}
