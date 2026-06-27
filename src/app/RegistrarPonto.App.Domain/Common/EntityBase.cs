namespace RegistrarPonto.Domain.Common;

/// <summary>
/// Identificador base das entidades do app mobile.
/// O <see cref="Id"/> é gerado no dispositivo antes da persistência local e enviado à API
/// para garantir idempotência na sincronização.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Chave primária definida pelo app; reutilizada na API ao sincronizar.
    /// </summary>
    public Guid Id { get; set; }
}
